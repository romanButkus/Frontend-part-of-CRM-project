using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;


namespace CRMdesktop.Infrastructure
{
    class Animator
    {
        private static readonly TimeSpan _closeDuration = TimeSpan.FromSeconds(0.5);
        private static readonly TimeSpan _minimizeDuration = TimeSpan.FromSeconds(0.3);
        private static readonly TimeSpan _maximizeDuration = TimeSpan.FromSeconds(0.3);

        public static void Close(Border border)
        {
            if (border == null) return;

            int width = (int)border.ActualWidth;

            var animation = new DoubleAnimation(width, 0, _closeDuration)
            {
                EasingFunction = new PowerEase { Power = 3, EasingMode = EasingMode.EaseOut }
            };

            animation.Completed += OnCloseAnimationCompleted;
            border.BeginAnimation(FrameworkElement.WidthProperty, animation);

            static void OnCloseAnimationCompleted(object? sender, EventArgs e)
            {
                if (sender is AnimationClock clock)
                    clock.Completed -= OnCloseAnimationCompleted;

                Application.Current.Shutdown();
            }
        }

        public static void Maximize(Border border, Window window)
        {
            if (border == null || window == null) return;

            var targetState = window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

            AnimateWindowResize(border, window, targetState);
        }

        public static void Minimize(Border border, Window window)
        {
            if (border == null || window == null) return;

            var actualHeight = (int)window.ActualHeight;
            var actualwidth = (int)window.ActualWidth;

            var hideHeight = new DoubleAnimation(actualHeight, 0, _minimizeDuration)
            {
                EasingFunction = new PowerEase { Power = 2, EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop
            };
            
            var hideWidth = new DoubleAnimation(actualwidth, 0, _minimizeDuration)
            {
                EasingFunction = new PowerEase { Power = 2, EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop
            };

            hideHeight.Completed += (s, e) => window.WindowState = WindowState.Minimized;

            border.BeginAnimation(FrameworkElement.HeightProperty, hideHeight);
            border.BeginAnimation(FrameworkElement.HeightProperty, hideWidth);
        }

        private static void AnimateWindowResize(Border border, Window window, WindowState targetState)
        {
            var actualHeight = (int)window.ActualHeight;

            var shrinkHeight = new DoubleAnimation(actualHeight, 0, _maximizeDuration)
            {
                EasingFunction = new PowerEase { EasingMode = EasingMode.EaseInOut, Power = 3 },
            };

            shrinkHeight.Completed += (s, e) =>
            {
                window.WindowState = targetState;

                var targetHeight = (int)window.ActualHeight;

                var growHeight = new DoubleAnimation(0, targetHeight, _maximizeDuration)
                {
                    EasingFunction = new PowerEase { EasingMode = EasingMode.EaseInOut, Power = 3 },
                    FillBehavior = FillBehavior.Stop
                };

                border.BeginAnimation(FrameworkElement.HeightProperty, growHeight);
            };

            border.BeginAnimation(FrameworkElement.HeightProperty, shrinkHeight);
        }
    }
}