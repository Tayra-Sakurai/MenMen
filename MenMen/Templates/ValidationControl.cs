// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

// To add another templated control to this project (which already has a
// Themes\Generic.xaml), run with `--IncludeDefaultStyle false` or `-I false`:
//
//     dotnet new winui-templatedcontrol -n NewName --IncludeDefaultStyle false
//
// Then open Themes\Generic.xaml and add a <Style TargetType="local:NewName">
// block. Without it, the new control will render blank at runtime.

namespace MenMen.Templates
{
    [ContentProperty(Name = nameof(Content))]
    [TemplatePart(Name = "ErrorMessageBlock", Type = typeof(TextBlock))]
    public sealed partial class ValidationControl : Control
    {
        private TextBlock? errorMessageBlock;

        public ValidationControl()
        {
            DefaultStyleKey = typeof(ValidationControl);
        }

        protected override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            errorMessageBlock = (TextBlock)GetTemplateChild("ErrorMessageBlock");
        }

        public string PropertyName
        {
            get => (string)GetValue(PropertyNameProperty);
            set => SetValue(PropertyNameProperty, value);
        }

        public static DependencyProperty PropertyNameProperty { get; } = DependencyProperty.Register(
            nameof(PropertyName),
            typeof(string),
            typeof(ValidationControl),
            new(string.Empty, PropertyNameChangedCallback));

        public FrameworkElement Content
        {
            get => (FrameworkElement)GetValue(ContentProperty);
            set => SetValue(ContentProperty, value);
        }

        public static DependencyProperty ContentProperty { get; } = DependencyProperty.Register(
            nameof(Content),
            typeof(FrameworkElement),
            typeof(ValidationControl),
            null);

        public INotifyDataErrorInfo NotifyDataErrorInfo
        {
            get => (INotifyDataErrorInfo)GetValue(NotifyDataErrorInfoProperty);
            set => SetValue(NotifyDataErrorInfoProperty, value);
        }

        public static DependencyProperty NotifyDataErrorInfoProperty { get; } = DependencyProperty.Register(
            nameof(NotifyDataErrorInfo),
            typeof(INotifyDataErrorInfo),
            typeof(ValidationControl),
            new(default, NotifyDataErrorInfoChangedCallback));

        private static void NotifyDataErrorInfoChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ValidationControl control = (ValidationControl)d;

            if (e.OldValue is INotifyDataErrorInfo notifyDataErrorInfo)
                notifyDataErrorInfo.ErrorsChanged -= control.NotifyDataErrorInfo_ErrorsChanged;
            if (e.NewValue is INotifyDataErrorInfo notifyDataErrorInfo1)
                notifyDataErrorInfo1.ErrorsChanged += control.NotifyDataErrorInfo_ErrorsChanged;

            control.GetErrors();
        }

        private static void PropertyNameChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ValidationControl control = (ValidationControl)d;

            control.GetErrors();
        }

        private void NotifyDataErrorInfo_ErrorsChanged(object? sender, DataErrorsChangedEventArgs e)
        {
            GetErrors();
        }

        private void GetErrors()
        {
            if (NotifyDataErrorInfo is null ||
                string.IsNullOrEmpty(PropertyName) ||
                errorMessageBlock is null)
                return;

            ValidationResult? error = NotifyDataErrorInfo.GetErrors(PropertyName).OfType<ValidationResult>().FirstOrDefault();

            if (error is not null)
                errorMessageBlock.Text = error.ErrorMessage;
            else
                errorMessageBlock.Text = string.Empty;
        }
    }
}
