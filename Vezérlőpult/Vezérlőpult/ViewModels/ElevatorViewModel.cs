using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vezérlőpult.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor = 0;
        private string _message = "";

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set { _currentFloor = value; OnPropertyChanged(nameof(CurrentFloor)); OnPropertyChanged(nameof(FloorName)); }
        }

        public string Message
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged(nameof(Message)); }
        }

        public string FloorName
        {
            get
            {
                if(CurrentFloor == 0)
                {
                    return "Ground floor";
                }
                else if(CurrentFloor == 5)
                {
                    return "Top floor";
                }
                else
                {
                    return "Floor" + _currentFloor;
                }
            }
        }

        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }

        public ElevatorViewModel()
        {
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(()=>MoveDown())  ;
        }


        public void MoveUp()
        {
            if(CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = string.Empty;

            }
            else
            {

                Message = "This is the top floor!";
            }
        }

        public void MoveDown()
        {
            if (CurrentFloor > 0)
            {
                CurrentFloor--;
                Message = string.Empty;

            }
            else
            {
                Message = "This is the ground floor!";

            }
        }

    }
}
