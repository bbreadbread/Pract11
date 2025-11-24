using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Pract11.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public Patient? selectedPatient { get; set; }
        public Doctor Doctor { get; set; }
        public static ObservableCollection<Patient> Patients { get; set; } = new ObservableCollection<Patient>();

        public MainPage(Doctor _doctor)
        {
            InitializeComponent();
            DataContext = this;
            Doctor = _doctor;
            LoadPatients();
        }

        public static void LoadPatients()
        {
            Patients.Clear();

            if (!Directory.Exists("Users")) return;

            foreach (var file in Directory.GetFiles("Users", "P_*.json"))
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var p = JsonSerializer.Deserialize<Patient>(json);
                    if (p != null) Patients.Add(p);
                }
                catch { }
            }
        }        

        private void Create(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePage());
        }

        private void Appointment(object sender, RoutedEventArgs e)
        {
            if (selectedPatient != null)
            {
                NavigationService.Navigate(new AppointmentPage(selectedPatient,Doctor));
            }
        }

        private void Change(object sender, RoutedEventArgs e)
        {
            if (selectedPatient != null)
            {
                NavigationService.Navigate(new EditPage(selectedPatient));
            }
            
        }

        private void backBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
