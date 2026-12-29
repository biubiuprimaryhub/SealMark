using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SealMark.App.ViewModels
{
    public partial class PropertySettingsUserControlViewModel : ObservableObject, INotifyDataErrorInfo
    {
        [ObservableProperty]
        private int _watermarkTypeIndex = 0;
        [ObservableProperty]
        private string _watermarkText = string.Empty;
        [ObservableProperty]
        private string _watermarkImgPath=string.Empty;
        [ObservableProperty]
        private Color _markColor = Color.Parse("#80FFFFFF");
        [ObservableProperty]
        private double _markRotation = 0;
        [ObservableProperty]
        private decimal? _markTextSize = 30;
        [ObservableProperty]
        private int _markPlacementMode = 0;
        [ObservableProperty]
        private int? _xGap = 50;
        [ObservableProperty]
        private int? _yGap = 50;
        [ObservableProperty]
        private bool _gapItemVisible = false;
        [ObservableProperty]
        private IImage _watermarkImg;
        [ObservableProperty]
        private bool _watermarkTextItemVisible = true;
        [ObservableProperty]
        private bool _watermarkImgItemVisible = false;
        [ObservableProperty]
        private double? _watermarkImgScaleFactor = 1.0;
        [ObservableProperty]
        private double _watermarkImgOpacity = 0;

        private readonly Dictionary<string, List<string>> _errors = new();

        public IStorageProvider? StorageProvider { get; set; } = null;

        #region 错误相关
        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (propertyName != null && _errors.TryGetValue(propertyName, out var errs))
                return errs;
            return Array.Empty<string>();
        }
        protected void AddError(string propertyName, string error)
        {
            if (!_errors.ContainsKey(propertyName))
                _errors[propertyName] = new List<string>();
            if (!_errors[propertyName].Contains(error))
            {
                _errors[propertyName].Add(error);
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            }
        }
        protected void ClearErrors(string propertyName)
        {
            if (_errors.Remove(propertyName))
            {
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            }
        } 
        #endregion
        partial void OnMarkPlacementModeChanged(int value)
        {
            GapItemVisible = value == 1;
        }
        partial void OnWatermarkTypeIndexChanged(int value)
        {
            WatermarkTextItemVisible = value == 0;
            WatermarkImgItemVisible = value == 1;
        }
        partial void OnMarkTextSizeChanged(decimal? oldValue, decimal? newValue)
        {
            ValidateNum1To1000(nameof(MarkTextSize), newValue);
        }
        partial void OnXGapChanged(int? oldValue, int? newValue)
        {
            ValidateNum1To1000(nameof(XGap), newValue);
        }
        partial void OnYGapChanged(int? oldValue, int? newValue)
        {
            ValidateNum1To1000(nameof(YGap), newValue);
        }
        private void ValidateNum1To1000(string propertyName, decimal? value)
        {
            ClearErrors(propertyName);
            if (!value.HasValue|| value.Value < 1 || value.Value > 1000 || value.Value % 1 != 0)
            {
                AddError(propertyName, "请输入1~1000之间的整数");
                return;
            }
        }
        partial void OnWatermarkImgScaleFactorChanged(double? oldValue, double? newValue)
        {
            ClearErrors(nameof(WatermarkImgScaleFactor));
            if (!newValue.HasValue|| newValue.Value < 0.01 || newValue.Value > 50)
            {
                AddError(nameof(WatermarkImgScaleFactor), "请输入0.01~50之间的数");
                return;
            }
        }
        [RelayCommand]
        private async Task SelectWatermarkPNGAsync()
        {
            if (StorageProvider == null) return;

            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "选择水印图片",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("图片文件") { Patterns = new[] { "*.png"} }
                }
            });
            var file= files.FirstOrDefault();
            if (file == null)
                return;
            var path = file.TryGetLocalPath();
            if (!string.IsNullOrEmpty(path))
            {
                WatermarkImgPath = path;
                using (var stream= File.OpenRead(path))
                {
                    if(WatermarkImg!=null)
                    {
                        (WatermarkImg as IDisposable).Dispose();//释放旧资源
                    }
                    WatermarkImg = new Bitmap(stream);
                }
            }
        }
    }
}
