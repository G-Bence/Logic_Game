using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Logic_Game
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> left_l = new List<string>() {"Cabage", "Goat", "Wolf", "Master"};
        List<string> right_l = new List<string>();
        public MainWindow()
        {
            InitializeComponent();


            Left_land.ItemsSource = left_l;
            Right_land.ItemsSource = right_l;
        }

        private void Boat_Click(object sender, RoutedEventArgs e)
        {
            /* List<string> left_l_mod = left_l;
             List<string> right_l_mod = right_l;*/

            if (Left_land.SelectedItem != null)
            {
                if (right_l.Contains("Master") && Left_land.SelectedItem != "Master")
                {
                    right_l.Remove("Master");
                    left_l.Add("Master");

                    Left_land.Items.Refresh();
                    Right_land.Items.Refresh();

                    if ((Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Wolf") && !Left_land.Items.Contains("Master")) || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Wolf") && !Right_land.Items.Contains("Master"))
                    {
                        MessageBox.Show(this, "The Wolf would eat the Goat without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                        System.Windows.Application.Current.Shutdown();
                        return;
                    }

                    else if (Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Cabage") && !Left_land.Items.Contains("Master") || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Cabage") && !Right_land.Items.Contains("Master"))
                    {
                        MessageBox.Show(this, "The Goat would eat the Cabage without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                        System.Windows.Application.Current.Shutdown();
                        return;
                    }
                }

                left_l.Remove(Left_land.SelectedItem.ToString());
                right_l.Add(Left_land.SelectedItem.ToString());

                if (Left_land.SelectedItem != "Master")
                {
                    left_l.Remove("Master");
                    right_l.Add("Master");
                }

                Left_land.Items.Refresh();
                Right_land.Items.Refresh();

                if ((Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Wolf") && !Left_land.Items.Contains("Master")) || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Wolf") && !Right_land.Items.Contains("Master"))
                {
                    MessageBox.Show(this, "The Wolf would eat the Goat without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                    System.Windows.Application.Current.Shutdown();
                    return;
                }

                else if (Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Cabage") && !Left_land.Items.Contains("Master") || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Cabage") && !Right_land.Items.Contains("Master"))
                {
                    MessageBox.Show(this, "The Goat would eat the Cabage without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                    System.Windows.Application.Current.Shutdown();
                    return;
                }

                if (Left_land.Items.Count <= 0)
                {
                    MessageBox.Show(this, "You won the game", "Congratuation.", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                    System.Windows.Application.Current.Shutdown();
                }
                
                return;
            }

            if (Right_land.SelectedItem != null)
            {
                if (left_l.Contains("Master") && Right_land.SelectedItem != "Master")
                {
                    left_l.Remove("Master");
                    right_l.Add("Master");

                    Left_land.Items.Refresh();
                    Right_land.Items.Refresh();

                    if ((Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Wolf") && !Left_land.Items.Contains("Master")) || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Wolf") && !Right_land.Items.Contains("Master"))
                    {
                        MessageBox.Show(this, "The Wolf would eat the Goat without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                        System.Windows.Application.Current.Shutdown();
                        return;
                    }

                    else if (Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Cabage") && !Left_land.Items.Contains("Master") || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Cabage") && !Right_land.Items.Contains("Master"))
                    {
                        MessageBox.Show(this, "The Goat would eat the Cabage without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                        System.Windows.Application.Current.Shutdown();
                        return;
                    }
                }

                right_l.Remove(Right_land.SelectedItem.ToString());
                left_l.Add(Right_land.SelectedItem.ToString());


                if (Right_land.SelectedItem != "Master")
                {
                    right_l.Remove("Master");
                    left_l.Add("Master");
                }

                Left_land.Items.Refresh();
                Right_land.Items.Refresh();

                if ((Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Wolf") && !Left_land.Items.Contains("Master")) || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Wolf") && !Right_land.Items.Contains("Master"))
                {
                    MessageBox.Show(this, "The Wolf would eat the Goat without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                    System.Windows.Application.Current.Shutdown();
                    return;
                }

                else if (Left_land.Items.Contains("Goat") && Left_land.Items.Contains("Cabage") && !Left_land.Items.Contains("Master") || Right_land.Items.Contains("Goat") && Right_land.Items.Contains("Cabage") && !Right_land.Items.Contains("Master"))
                {
                    MessageBox.Show(this, "The Goat would eat the Cabage without the Master", "Skill Issue", MessageBoxButton.OK, MessageBoxImage.Warning);
                    System.Windows.Application.Current.Shutdown();
                    return;
                }

                if (Left_land.Items.Count <=0)
                {
                    MessageBox.Show(this, "You won the game", "Congratuation.", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                    System.Windows.Application.Current.Shutdown();
                }

                return;
            }
        }
    }
}