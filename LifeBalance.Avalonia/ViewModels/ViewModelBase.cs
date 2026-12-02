using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LifeBalance.Avalonia.ViewModels
{
    /// <summary>
    /// Base class for all ViewModels providing INotifyPropertyChanged and common status state.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        private bool _isBusy;
        private string _statusMessage;
        private bool _isError;

        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsBusy
        {
            get => _isBusy;
            protected set => SetProperty(ref _isBusy, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            protected set
            {
                if (SetProperty(ref _statusMessage, value))
                    RaisePropertyChanged(nameof(HasStatusMessage));
            }
        }

        public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

        public bool IsError
        {
            get => _isError;
            protected set => SetProperty(ref _isError, value);
        }

        protected void SetStatus(string message, bool isError = false)
        {
            IsError = isError;
            StatusMessage = message;
        }

        protected void ClearStatus()
        {
            IsError = false;
            StatusMessage = string.Empty;
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            RaisePropertyChanged(propertyName);
            return true;
        }

        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
