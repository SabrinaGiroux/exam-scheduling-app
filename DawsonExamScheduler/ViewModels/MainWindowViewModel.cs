using ExamBooking.BusinessLogic.Users;
using ExamBooking.BusinessLogic;
using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using ExamBooking.Data;
using System.Reactive;
using ReactiveUI;
using DawsonExamScheduler.ViewModels;


namespace DawsonExamScheduler.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private ViewModelBase _content = null!;
        private readonly UserManager _userManager;

        private readonly ExamManager _examManager;

        private readonly ResourceManager _resourceManager;
        private readonly ExamBookingContext _context;

        User? LoggedInUser;

        public ViewModelBase Content
        {
            get => _content;
            set => this.RaiseAndSetIfChanged(ref _content, value);
        }

        public MainWindowViewModel()
        {
            _context = new ExamBookingContext();
            _userManager = new UserManager(_context);
            _examManager = new ExamManager(_context);
            _resourceManager = new ResourceManager(_context);
            ShowWelcome();
        }

        private void ShowWelcome()
        {
            var vm = new WelcomeViewModel();
            vm.LoginRequested.Subscribe(_ =>
            {
                Console.WriteLine("LoginRequested fired.");
                ShowLogin();
            });
            vm.RegisterRequested.Subscribe(_ =>
            {
                Console.WriteLine("RegisterRequested fired.");
                ShowRegister();
            });

            Content = vm;
        }

        private void ShowLogin()
        {
            Console.WriteLine("Switching to LoginViewModel");
            var vm = new LoginViewModel(_userManager);
            vm.Login.Subscribe(_ =>
            {
                try
                {
                    var user = vm.LoginUser();
                    if (user != null)
                    {
                        Console.WriteLine($"Login succeeded, user: {user.Username}");
                        PrepareMainPage(user);
                    }
                    else
                    {
                        Console.WriteLine("Login failed: wrong username or password.");
                        vm.StatusMsg = "Login failed: wrong username or password.";
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception during login: {ex.Message}");
                    vm.StatusMsg = $"Error: {ex.Message}";
                }
            });
            vm.BackRequested.Subscribe(_ => ShowWelcome());
            Content = vm;
        }

        private void ShowRegister()
        {
            var vm = new RegisterViewModel(_userManager);
            vm.RegisterSucceeded.Subscribe(_ => ShowLogin());
            vm.BackRequested.Subscribe(_ => ShowWelcome());
            Content = vm;
        }

        public void PrepareMainPage(User? u)
        {
            var dashboardVM = new DashboardViewModel(u);
            if (u == null)
            {
                Console.WriteLine("PrepareMainPage called with null user");
                return;
            }

            LoggedInUser = u;
            Console.WriteLine($"Navigating to Dashboard for user: {u.Username}");

            //Log out
            dashboardVM.LogoutRequested.Subscribe(_ =>
            {
                Console.WriteLine("Logging out...");
                LoggedInUser = null;
                ShowWelcome();
            });

            // Edit user acc
            dashboardVM.EditRequested.Subscribe(_ =>
            {
                var editVM = new EditAccountViewModel(LoggedInUser!);

                editVM.SaveRequested.Subscribe(_ =>
                {
                    Console.WriteLine("User info updated successfully");
                    _userManager.UpdateUser(LoggedInUser!);
                    PrepareMainPage(LoggedInUser);
                });

                editVM.CancelRequested.Subscribe(_ =>
                {
                    Console.WriteLine("User cancelled editing - Keep the current info of user");
                    PrepareMainPage(LoggedInUser);
                });

                Content = editVM;
            });

            //Delete user account
            dashboardVM.DeleteRequested.Subscribe(_ =>
            {
                var confirmVM = new DeleteConfirmViewModel();

                confirmVM.Confirmed.Subscribe(_ =>
                {
                    if (_userManager.DeleteUser(u.UserID))
                    {
                        Console.WriteLine("User deleted successfully!");
                        LoggedInUser = null;
                        ShowWelcome();
                    }
                    else
                    {
                        Console.WriteLine("Failed to delete user");
                        PrepareMainPage(LoggedInUser);
                    }
                });

                confirmVM.Cancelled.Subscribe(_ =>
                {
                    Console.WriteLine("User cancelled deletion - User account is NOT deleted");
                    PrepareMainPage(LoggedInUser);
                });

                Content = confirmVM;
            });

            //If teacher, setup routing to Teacher's Dashboard
            if (u.Role == "Teacher")
            {
                dashboardVM.TeacherDashboardRequested.Subscribe(_ =>
                {
                    ShowTeacherDashboard();
                });
            }
            if (u.Role == "Student")
            {
                dashboardVM.StudentDashboardRequested.Subscribe(_ =>
                {
                    ShowStudentDashboard();
                });
            }


            Content = dashboardVM;
        }

        //Teacher dashboard
        public void ShowTeacherDashboard()
        {
            var teacherMenu = new TeacherDashboardViewModel();

            teacherMenu.ManageExamsRequested.Subscribe(_ => ShowManageExamMenu());
            teacherMenu.ManageResourcesRequested.Subscribe(_ => ShowManageResourceMenu());
            teacherMenu.SeeAllExamsRequested.Subscribe(_ => ShowAllExams());
            teacherMenu.SeeYourExamsRequested.Subscribe(_ => ShowYourExams());
            teacherMenu.ViewAttendeesRequested.Subscribe(_ => { ShowExamAttendeeSelector(); });
            teacherMenu.BackRequested.Subscribe(_ => PrepareMainPage(LoggedInUser));

            Content = teacherMenu;
        }


        //student dashboard
        public void ShowStudentDashboard()
        {
            var studentVM = new StudentDashboardViewModel();

            List<Exam> exams = _examManager.ViewAllExams();
            List<Exam> studentExams = _examManager.GetStudentExams(LoggedInUser, DateTime.Now, DateTime.Now.AddYears(1));

            // show calendar view of exams
            studentVM.ViewCalendarRequested.Subscribe(_ =>
            {
                var exams = _examManager.ViewAllExams();
                var vm = new CalendarViewModel(exams);
                vm.GoBackCommand.Subscribe(_ => ShowStudentDashboard());
                vm.ShowAll.Subscribe(_ =>
                {
                    vm.ExamMsg = "All Exams:";
                    vm.SetList(new ObservableCollection<Exam>(exams));
                });
                vm.ShowYourExams.Subscribe(_ =>
                {
                    vm.ExamMsg = "Your Exams:";
                    if (LoggedInUser.Role == "Student")
                    {
                        var studentExams = _examManager.GetStudentExams(
                             (Student)LoggedInUser,
                             DateTime.Now,
                             DateTime.Now.AddYears(1)
                             );
                        vm.SetList(new ObservableCollection<Exam>(studentExams));
                    }
                });
                Content = vm;
            });
            //show all exams
            studentVM.SeeAllExamsRequested.Subscribe(_ =>
            {
                var allExams = _examManager.ViewAllExams();
                var vm = new FilteredExamListViewModel(allExams, "All Exams");
                vm.BackRequested.Subscribe(_ => ShowStudentDashboard());
                Content = vm;
            });
            //Book an exam
            studentVM.BookExamRequested.Subscribe(_ =>
            {
                ShowBookExam(exams);
            });
            //Show current student's exams
            studentVM.ViewExamsRequested.Subscribe(_ =>
            {
                ShowYourExams();
            });
            //show resources of a specific exams that student booked
            studentVM.ViewResourcesRequested.Subscribe(_ =>
            {
                var exams = _examManager.GetStudentExams((Student)LoggedInUser, DateTime.Now, DateTime.Now.AddMonths(3));
                if (exams.Count == 0)
                {
                    Console.WriteLine("You are not registered for any exams");
                    return;
                }

                var selectExamVM = new SelectExamViewModel(exams);
                selectExamVM.ExamSelected.Subscribe(exam =>
                {
                    var vm = new ViewResourcesForExamViewModel(exam, _resourceManager);
                    vm.BackRequested.Subscribe(__ => ShowStudentDashboard());
                    Content = vm;
                });
                selectExamVM.BackRequested.Subscribe(__ => ShowStudentDashboard());

                Content = selectExamVM;
            });
            // Book a resource(s) that teacher provided for the specific exam
            studentVM.BookResourceRequested.Subscribe(_ =>
            {
                var exams = _examManager.GetStudentExams((Student)LoggedInUser, DateTime.Now, DateTime.Now.AddMonths(3));
                if (exams.Count == 0)
                {
                    Console.WriteLine("You are not registered for any exams");
                    return;
                }

                var selectExamVM = new SelectExamViewModel(exams);
                selectExamVM.ExamSelected.Subscribe(exam =>
                {
                    var bookVM = new BookResourceForExamViewModel(exam, (Student)LoggedInUser, _resourceManager, _examManager);
                    bookVM.BackRequested.Subscribe(__ => ShowStudentDashboard());
                    Content = bookVM;
                });
                selectExamVM.BackRequested.Subscribe(__ => ShowStudentDashboard());

                Content = selectExamVM;
            });
            //cancel exam that student booked earlier
            studentVM.CancelExamRequested.Subscribe(_ =>
            {
                ShowCancelExam(studentExams);
            });
            //view attendees
            studentVM.ViewAttendeesRequested.Subscribe(_ =>
            {
                ShowExamAttendeeSelector();
            });
            //back to main dashboard
            studentVM.BackRequested.Subscribe(_ => PrepareMainPage(LoggedInUser));

            Content = studentVM;
        }


        public void ShowExamList(List<Exam> exams, string examMsg)
        {
            var vm = new ExamListViewModel(exams, examMsg, LoggedInUser, examToEdit =>
            {
                ShowExamDetails(examToEdit);
            });

            vm.ViewExamAttendees.Subscribe(_ =>
            {
                /* logic TODO*/
            });

            vm.GoBackCommand.Subscribe(_ =>
            {
                if (LoggedInUser.Role == "Teacher") ShowTeacherDashboard();
                else ShowStudentDashboard();
            });

            Content = vm;
        }


        public void ShowCreateExam()
        {
            var vm = new CreateExamViewModel(_examManager, _resourceManager, LoggedInUser);
            vm.CreateExam.Subscribe(_ =>
            {
                // Get list of teachers exams 
                List<Exam> teacherExams = _examManager.GetTeacherExams(
                    LoggedInUser.UserID,
                    DateTime.Now,
                    DateTime.Now.AddYears(1)
                );
                bool success = vm.AddNewExam(teacherExams);
                if (success)
                {
                    List<Exam> exams = _examManager.ViewAllExams();
                    ShowExamList(exams, "All Exams");
                }
            });
            vm.GoBackCommand.Subscribe(_ =>
            {
                ShowTeacherDashboard();
            });
            Content = vm;
        }

        public void ShowExamDetails(Exam exam)
        {
            var vm = new ExamViewModel(exam, _examManager);

            // Only allow delete if current user is the creator
            if (LoggedInUser is Teacher teacher && teacher.UserID == exam.TeacherId)
            {
                vm.Delete.Subscribe(_ =>
                {
                    bool deleted = _examManager.DeleteExam(vm._examId);
                    if (deleted)
                    {
                        var exams = _examManager.GetTeacherExams(teacher.UserID, DateTime.Now, DateTime.Now.AddYears(1));
                        ShowExamList(exams, "Your Created Exams");
                    }
                    else
                    {
                        vm.StatusMsg = "error deleting this exam";
                    }
                });
            }
            else
            {
                // Disable delete button visually OR do nothing
                vm.StatusMsg = "You do not have permission to delete this exam";
            }

            vm.GoBackCommand.Subscribe(_ =>
            {
                var exams = _examManager.GetTeacherExams(LoggedInUser.UserID, DateTime.Now, DateTime.Now.AddYears(1));
                ShowExamList(exams, "Your Created Exams");
            });

            Content = vm;
        }

        public void ShowManageExamMenu()
        {
            var vm = new ManageExamMenuViewModel();

            List<Exam> exams;
            if (LoggedInUser is Teacher teacher)
            {
                exams = _examManager.GetTeacherExams(teacher.UserID, DateTime.Now, DateTime.Now.AddYears(1));
            }
            else
            {
                exams = new List<Exam>();
            }

            vm.CreateRequested.Subscribe(_ => ShowCreateExam());
            vm.EditRequested.Subscribe(_ => ShowExamList(exams, "Exams"));
            vm.DeleteRequested.Subscribe(_ => ShowExamList(exams, "Exams"));
            vm.BackRequested.Subscribe(_ => ShowTeacherDashboard());
            Content = vm;
        }

        public void ShowManageResourceMenu()
        {
            var vm = new ManageResourceMenuViewModel();
            vm.ViewRequested.Subscribe(_ => { ShowExamSelectorForResources(); });
            vm.AddRequested.Subscribe(_ => ShowAddResource());
            vm.UpdateRequested.Subscribe(_ => ShowUpdateResource());
            vm.RemoveRequested.Subscribe(_ => ShowRemoveResource());
            vm.SortRequested.Subscribe(_ => ShowFilteredResourceList());
            vm.BackRequested.Subscribe(_ => ShowTeacherDashboard());
            Content = vm;
        }

        public void ShowExamAttendeeSelector()
        {
            var allExams = _examManager.ViewAllExams();

            var selectExamVM = new SelectExamViewModel(allExams);
            selectExamVM.ExamSelected.Subscribe(exam =>
            {
                ShowExamAttendees(exam);
            });
            selectExamVM.BackRequested.Subscribe(_ =>
            {
                if (LoggedInUser?.Role == "Teacher")
                    ShowTeacherDashboard();
                else
                    ShowStudentDashboard();
            });
            selectExamVM.FilterByUser.Subscribe(_ =>
            {
                // get user by username
                User chosenUser = _userManager.GetUserByUsername(selectExamVM.FilterUser);
                if (chosenUser == null) { selectExamVM.FilterUser = ""; }
                // if they are a student, filter exams, else, catch exception
                try
                {
                    Student chosenStudent = (Student)chosenUser;
                    var filteredExams = _examManager.GetStudentExams(
                        chosenStudent,
                        DateTime.Now,
                        DateTime.Now.AddYears(1)
                    );
                    selectExamVM.SetList(new ObservableCollection<Exam>(filteredExams)); 

                }
                catch
                {
                    selectExamVM.FilterUser = "";
                }

            });

            Content = selectExamVM;
        }
        public void ShowExamAttendees(Exam exam)
        {
            var vm = new ExamAttendeeViewModel(exam);
            vm.GoBackRequested.Subscribe(_ =>
            {
                if (LoggedInUser?.Role == "Teacher")
                    ShowTeacherDashboard();
                else
                    ShowStudentDashboard();
            });

            Content = vm;
        }

        public void ShowBookExam(List<Exam> exams)
        {
            var vm = new ExamBookingViewModel(exams);
            Content = vm;
            vm.BookExam.Subscribe(_ =>
            {
                try
                {
                    Student student = (Student)LoggedInUser;

                    // Get exams for the student
                    List<Exam> studentExams = _examManager.GetStudentExams(
                    student,
                    DateTime.Now,
                    DateTime.Now.AddYears(1)
                    );

                    // Add an attendee, display an error message if it doesn't succeed
                    string msg = _examManager.AddAttendee(vm.SelectedExam.ExamID, student, exams);
                    if (msg != "")
                    {
                        vm.ErrorMsg = msg;
                    }
                    else {
                        ShowYourExams();
                    }
                }
                catch
                {
                    return;
                }

            });
            vm.GoBackCommand.Subscribe(_ =>
            {
                ShowStudentDashboard();
            });
        }
        public void ShowCancelExam(List<Exam> exams)
        {
            var vm = new CancelExamViewModel(exams);
            Content = vm;
            vm.CancelExam.Subscribe(_ =>
            {
                try
                {
                    Student student = (Student)LoggedInUser;
                    _examManager.RemoveAttendee(vm.SelectedExam.ExamID, student);
                }
                catch
                {
                    return;
                }

            });
            vm.GoBackCommand.Subscribe(_ =>
            {
                if (LoggedInUser.Role == "Teacher")
                {
                    ShowManageExamMenu();
                }
                else
                {
                    ShowStudentDashboard();
                }
                
            });
        }

        public void ShowAllExams()
        {
            var allExams = _examManager.ViewAllExams();
            var vm = new FilteredExamListViewModel(allExams, "All Exams");
            vm.BackRequested.Subscribe(_ => ShowTeacherDashboard());
            Content = vm;
        }

        public void ShowYourExams()
        {
            if (LoggedInUser == null) return;

            List<Exam> yourExams = new();

            if (LoggedInUser.Role == "Teacher")
            {
                yourExams = _examManager.GetTeacherExams(
                    LoggedInUser.UserID,
                    DateTime.Now,
                    DateTime.Now.AddYears(1)
                );
            }
            //casting
            else if (LoggedInUser is Student student)
            {
                yourExams = _examManager.GetStudentExams(
                    student,
                    DateTime.Now,
                    DateTime.Now.AddYears(1)
                );
            }

            var vm = new FilteredExamListViewModel(yourExams, "Your Exams");

            vm.BackRequested.Subscribe(_ =>
            {
                if (LoggedInUser.Role == "Teacher")
                    ShowTeacherDashboard();
                else
                    ShowStudentDashboard();
            });

            Content = vm;
        }

        public void ShowResourcesOfExam(Exam exam)
        {
            var allResources = _resourceManager.GetResourcesForExam(exam.ExamID);

            var nonRoomResources = allResources
                .Where(r => r.GetType() != typeof(ExaminationRoom))
                .ToList();

            var vm = new ViewResourcesForExamViewModel(exam, _resourceManager);
            vm.BackRequested.Subscribe(_ => ShowManageResourceMenu());
            Content = vm;
        }
        public void ShowExamSelectorForResources()
        {
            if (LoggedInUser is not Teacher teacher)
                return;

            var exams = _examManager.GetTeacherExams(
                teacher.UserID,
                DateTime.Now,
                DateTime.Now.AddMonths(6)
            );

            var selectExamVM = new SelectExamViewModel(exams);

            selectExamVM.ExamSelected.Subscribe(exam =>
            {
                ShowResourcesOfExam(exam);
            });

            selectExamVM.BackRequested.Subscribe(_ =>
            {
                ShowManageResourceMenu();
            });

            Content = selectExamVM;
        }


        //Add resource
        public void ShowAddResource()
        {
            if (LoggedInUser is not Teacher teacher) return;

            var vm = new AddResourceViewModel(_examManager, _resourceManager, teacher);

            vm.ResourceAdded.Subscribe(_ => ShowManageResourceMenu());
            vm.BackRequested.Subscribe(_ => ShowManageResourceMenu());

            Content = vm;
        }
        //Update a resource
        public void ShowUpdateResource()
        {
            var allResources = _resourceManager.GetAllResources();
            var vm = new UpdateResourceViewModel(allResources, _resourceManager);

            vm.BackRequested.Subscribe(_ =>
            {
                ShowManageResourceMenu();
            });

            Content = vm;
        }
        //Remove/delete a resource
        public void ShowRemoveResource()
        {
            if (LoggedInUser is not Teacher teacher) return;

            var allResources = _resourceManager.GetAllResources();
            var allExams = _examManager.ViewAllExams();

            var vm = new RemoveResourceViewModel(allResources);

            vm.RemoveResourceRequested.Subscribe(resourceId =>
            {
                try
                {
                    // check if the resource has an exam associated with it 
                    bool hasExam = _resourceManager.IsResourceInUse(allExams, resourceId);

                    if (hasExam)
                    {
                        vm.ErrorMsg = "This resource is currently associated with an exam. Please delete the exam first.";
                        return;
                    }

                    bool success = _resourceManager.RemoveResource(resourceId);
                    if (success)
                    {
                        Console.WriteLine($"Resource ID {resourceId} removed successfully");
                        ShowManageResourceMenu();
                    }
                    else
                    {
                        Console.WriteLine($"Failed to remove resource with ID {resourceId}");
                    }
                }
                catch (Exception ex)
                {
                    vm.ErrorMsg = "Exception while removing resource: " + ex.Message;
                }
            });

            vm.BackRequested.Subscribe(_ => ShowManageResourceMenu());

            Content = vm;
        }
        //Show all the resources in this program w filtering&sorting
        public void ShowFilteredResourceList()
        {
            var allResources = _resourceManager.GetAllResources();
            var vm = new FilteredResourceListViewModel(allResources);

            vm.BackRequested.Subscribe(_ => ShowManageResourceMenu());
            Content = vm;
        }
    }
}