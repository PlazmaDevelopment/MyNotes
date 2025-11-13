using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MyNotes;

public partial class TutorialsWindow : Window
{
    public TutorialsWindow()
    {
        InitializeComponent();
    }

    private void StartDemo_Click(object sender, RoutedEventArgs e)
    {
        // Show the demo canvas
        DemoCanvas.Visibility = Visibility.Visible;

        // Create storyboard for multiple animations
        var storyboard = new Storyboard();

        // Animation 1: Scale the text editing demo
        var scaleAnimation = new DoubleAnimation
        {
            From = 1,
            To = 1.3,
            Duration = TimeSpan.FromSeconds(1.5),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        Storyboard.SetTarget(scaleAnimation, DemoElement1);
        Storyboard.SetTargetProperty(scaleAnimation, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleX)"));
        storyboard.Children.Add(scaleAnimation);

        var scaleYAnimation = new DoubleAnimation
        {
            From = 1,
            To = 1.3,
            Duration = TimeSpan.FromSeconds(1.5),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        Storyboard.SetTarget(scaleYAnimation, DemoElement1);
        Storyboard.SetTargetProperty(scaleYAnimation, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleY)"));
        storyboard.Children.Add(scaleYAnimation);

        // Animation 2: Move the circle
        var moveXAnimation = new DoubleAnimation
        {
            From = 250,
            To = 300,
            Duration = TimeSpan.FromSeconds(2),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        Storyboard.SetTarget(moveXAnimation, DemoElement2);
        Storyboard.SetTargetProperty(moveXAnimation, new PropertyPath("(Canvas.Left)"));
        storyboard.Children.Add(moveXAnimation);

        // Animation 3: Rotate the rectangle
        var rotateAnimation = new DoubleAnimation
        {
            From = 0,
            To = 360,
            Duration = TimeSpan.FromSeconds(3),
            RepeatBehavior = RepeatBehavior.Forever
        };
        Storyboard.SetTarget(rotateAnimation, DemoElement3);
        Storyboard.SetTargetProperty(rotateAnimation, new PropertyPath("(UIElement.RenderTransform).(RotateTransform.Angle)"));
        storyboard.Children.Add(rotateAnimation);

        // Animation 4: Change text
        var textAnimation = new StringAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromSeconds(4),
            RepeatBehavior = RepeatBehavior.Forever
        };
        textAnimation.KeyFrames.Add(new DiscreteStringKeyFrame("Type here...", KeyTime.FromTimeSpan(TimeSpan.Zero)));
        textAnimation.KeyFrames.Add(new DiscreteStringKeyFrame("Hello World!", KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1))));
        textAnimation.KeyFrames.Add(new DiscreteStringKeyFrame("MyNotes Demo", KeyTime.FromTimeSpan(TimeSpan.FromSeconds(2))));
        textAnimation.KeyFrames.Add(new DiscreteStringKeyFrame("Interactive!", KeyTime.FromTimeSpan(TimeSpan.FromSeconds(3))));
        Storyboard.SetTarget(textAnimation, DemoText);
        Storyboard.SetTargetProperty(textAnimation, new PropertyPath("Text"));
        storyboard.Children.Add(textAnimation);

        // Start all animations
        storyboard.Begin();
    }
}
