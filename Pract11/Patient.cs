using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Pract11
{
    public class Patient : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _name = string.Empty;
        private string _lastName = string.Empty;
        private string _middleName = string.Empty;
        private string _birthday = string.Empty;
        private string _number = string.Empty;
        public string Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }
        public string MiddleName { get => _middleName; set { _middleName = value; OnPropertyChanged(); } }
        public string Birthday { get => _birthday; set { _birthday = value; OnPropertyChanged(); } }
       
        public string Number { get => _number; set { _number = value; OnPropertyChanged(); } }
        private ObservableCollection<AppointmentStory> _lastAppointments = new ObservableCollection<AppointmentStory>();
        public ObservableCollection<AppointmentStory> LastAppointment { get => _lastAppointments; set { if (_lastAppointments != value) { _lastAppointments = value; OnPropertyChanged(); } } }   

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public Patient()
        {

        }

        public Patient(string name, string lastname, string middlename, string birthday, string number, ObservableCollection<AppointmentStory> lastAppointment)
        {
            Number = number;
            Name = name;
            LastName = lastname;
            MiddleName = middlename;
            Birthday = birthday;
            LastAppointment = lastAppointment;
        }

    }
}
