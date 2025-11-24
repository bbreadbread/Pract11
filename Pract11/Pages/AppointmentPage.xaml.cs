using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using System.IO;

namespace Pract11.Pages
{
    /// <summary>
    /// Логика взаимодействия для AppointmentPage.xaml
    /// </summary>
    public partial class AppointmentPage : Page
    {
        public Patient Patient { get; set; }
        Doctor doctor;
   

          
        public AppointmentStory? CopyAppointment { get; set; } = new AppointmentStory();

        public AppointmentPage(Patient _patient, Doctor _doctor)
        {
            InitializeComponent();
            Patient = _patient;
            doctor = _doctor;
            DataContext = this;

        }

        private void Return(object sender, RoutedEventArgs e)
        {
           
            NavigationService.GoBack();
        }

        private void ListView_Selected(object sender, RoutedEventArgs e)
        {

            
        }

        private void Change(object sender, RoutedEventArgs e)
        {
            
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            
        }

        private void Add(object sender, RoutedEventArgs e)
        {
             if (CopyAppointment.Diagnosis != "" && CopyAppointment.Recomendations != "" && CopyAppointment.Date != "")
            {
                CopyAppointment.DoctorId = doctor.Id;
                Patient.LastAppointment.Add(CopyAppointment);
                string jsonString = JsonSerializer.Serialize(Patient);
                File.WriteAllText("P_" + Patient.Id + ".json", jsonString);
                CopyAppointment = new AppointmentStory();
            }
        }

        private void ListView_LostFocus(object sender, RoutedEventArgs e)
        {

        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          
        }


    }
}
