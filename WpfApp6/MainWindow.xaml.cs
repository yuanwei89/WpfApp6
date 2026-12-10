using _2026_WpfApp5;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Win32;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace WpfApp6
{
    public partial class MainWindow : Window
    {
        List<Student> students = new List<Student>();
        List<Teacher> teachers = new List<Teacher>();
        List<Course> courses = new List<Course>();
        List<Record> records = new List<Record>();
        private readonly (string Title, string Body, string Tip)[] tutorialSteps =
        {
            ("選擇學生", "從視窗上方「學生」下拉選單，選擇要辦理選課的學生。新增的選課紀錄會連結到目前選取的學生。", "辦理不同學生的選課時，請先切換學生再新增課程。"),
            ("瀏覽並挑選課程", "在「以教師分類課程」依授課教師瀏覽，或開啟「所有課程」查看課程清單。點選課程即可選取。", "選課前確認課程名稱、必選修類別、學分與開課班級。"),
            ("加入選課紀錄", "選好課程後，按中間的「選課」按鈕。新增成功後，紀錄會顯示在右側清單。", "同一位學生重複選擇相同課程時，系統會提示並避免重複登記。"),
            ("確認或退選", "在右側清單檢查已選課程。要取消時，先點選該筆紀錄，再按中間的「退選」。", "退選前請確認選取的是正確學生與課程的紀錄。"),
            ("儲存選課紀錄", "完成檢查後按中間的「存檔」，選擇檔案位置，即可將目前選課紀錄匯出為 JSON。", "匯出前先確認清單內容，並妥善保存產生的檔案。")
        };
        private int tutorialStepIndex;

        Student selectedStudent = null;
        Teacher selectedTeacher = null;
        Course selectedCourse = null;
        Record selectedRecord = null; // 補上這行宣告

        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
            UpdateTutorialStep();
        }

        private void UpdateTutorialStep()
        {
            var step = tutorialSteps[tutorialStepIndex];
            TutorialStepText.Text = $"步驟 {tutorialStepIndex + 1} / {tutorialSteps.Length}";
            TutorialTitleText.Text = step.Title;
            TutorialBodyText.Text = step.Body;
            TutorialTipText.Text = step.Tip;
            TutorialProgressBar.Value = tutorialStepIndex + 1;
            PreviousTutorialButton.IsEnabled = tutorialStepIndex > 0;
            NextTutorialButton.Content = tutorialStepIndex == tutorialSteps.Length - 1 ? "開始選課" : "下一步";
        }

        private void PreviousTutorialButton_Click(object sender, RoutedEventArgs e)
        {
            if (tutorialStepIndex == 0)
            {
                return;
            }

            tutorialStepIndex--;
            UpdateTutorialStep();
        }

        private void NextTutorialButton_Click(object sender, RoutedEventArgs e)
        {
            if (tutorialStepIndex < tutorialSteps.Length - 1)
            {
                tutorialStepIndex++;
                UpdateTutorialStep();
                return;
            }

            MainTabControl.SelectedItem = AllCoursesTabItem;
            CourseListBox.Focus();
        }

        private void InitializeData()
        {
            // 新增學生資料
            students.Add(new Student { StudentId = "S001", StudentName = "鍾濰遠" });
            students.Add(new Student { StudentId = "S002", StudentName = "鍾濰遠1" });
            students.Add(new Student { StudentId = "S003", StudentName = "鍾濰遠2" });
            StudentComboBox.ItemsSource = students;
            StudentComboBox.SelectedIndex = 0;

            // 新增教師資料
            Teacher teacher1 = new Teacher("陳定宏");
            teacher1.TeachingCourses.Add(new Course { CourseName = "視窗程式設計", OpeningClass = "五專三甲", Point = 2, Tutor = teacher1, Type = "必修" });
            teacher1.TeachingCourses.Add(new Course { CourseName = "資料結構", OpeningClass = "資工二丙", Point = 3, Tutor = teacher1, Type = "必修" });
            teacher1.TeachingCourses.Add(new Course { CourseName = "計算機程式", OpeningClass = "資工一丙", Point = 3, Tutor = teacher1, Type = "必修" });

            Teacher teacher2 = new Teacher("李育強");
            teacher2.TeachingCourses.Add(new Course { CourseName = "普通數學", OpeningClass = "教育學程", Point = 2, Tutor = teacher2, Type = "必修" });
            teacher2.TeachingCourses.Add(new Course { CourseName = "微積分", OpeningClass = "資工二甲", Point = 3, Tutor = teacher2, Type = "必修" });
            teacher2.TeachingCourses.Add(new Course { CourseName = "程式設計", OpeningClass = "資工一甲", Point = 3, Tutor = teacher2, Type = "必修" });

            Teacher teacher3 = new Teacher("林怡君");
            teacher3.TeachingCourses.Add(new Course { CourseName = "資料庫系統", OpeningClass = "資工三甲", Point = 3, Tutor = teacher3, Type = "必修" });
            teacher3.TeachingCourses.Add(new Course { CourseName = "作業系統", OpeningClass = "資工三乙", Point = 3, Tutor = teacher3, Type = "必修" });
            teacher3.TeachingCourses.Add(new Course { CourseName = "人工智慧", OpeningClass = "資工四甲", Point = 3, Tutor = teacher3, Type = "選修" });

            teachers.Add(teacher1);
            teachers.Add(teacher2);
            teachers.Add(teacher3);

            TeacherTreeView.ItemsSource = teachers;

            foreach (var teacher in teachers)
            {
                foreach (var course in teacher.TeachingCourses)
                {
                    courses.Add(course);
                }
            }
            CourseListBox.ItemsSource = courses;
        }

        private void StudentComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedStudent = StudentComboBox.SelectedItem as Student;
            if (selectedStudent != null)
            {
                StatusTextBlock1.Text = $"已選擇學生: {selectedStudent.StudentName}";
            }
        }

        private void TeacherTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (TeacherTreeView.SelectedItem is Teacher)
            {
                selectedTeacher = TeacherTreeView.SelectedItem as Teacher;
                StatusTextBlock1.Text = $"已選擇教師: {selectedTeacher.TeacherName}";
            }
            else if (TeacherTreeView.SelectedItem is Course)
            {
                selectedCourse = TeacherTreeView.SelectedItem as Course;
                StatusTextBlock1.Text = $"已選擇課程: {selectedCourse.CourseName}";
            }
        }

        private void CourseListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedCourse = CourseListBox.SelectedItem as Course;
            if (selectedCourse != null)
            {
                StatusTextBlock1.Text = $"已選擇課程: {selectedCourse.CourseName}";
            }
        }

        private void AddCourseButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedStudent == null || selectedCourse == null)
            {
                MessageBox.Show("請先選擇學生和課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                Record newRecord = new Record
                {
                    SelectedStudent = selectedStudent,
                    SelectedCourse = selectedCourse,
                };
                foreach (Record r in records)
                {
                    if (r.Equals(newRecord))
                    {
                        MessageBox.Show("該學生已選擇此課程！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                records.Add(newRecord);
                RecordListView.ItemsSource = records;
                RecordListView.Items.Refresh();
            }
        }

        private void DeleteCourseButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedRecord != null)
            {
                records.Remove(selectedRecord);
                RecordListView.ItemsSource = records;
                RecordListView.Items.Refresh();
            }
            else
            {
                MessageBox.Show("請先選擇要刪除的紀錄！", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RecordListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            selectedRecord = RecordListView.SelectedItem as Record;
            if (selectedRecord != null)
            {
                // 修正為 StatusTextBlock1
                StatusTextBlock1.Text = $"已選擇紀錄: {selectedRecord.SelectedStudent.StudentName} - {selectedRecord.SelectedCourse.CourseName}";
            }
            else
            {
                // 修正為 StatusTextBlock1
                StatusTextBlock1.Text = "未選擇紀錄";
            }
        }

        private void SaveCourseButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "儲存課程紀錄",
                DefaultExt = "json",
                AddExtension = true
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
                    WriteIndented = true,
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                };

                string jsonString = JsonSerializer.Serialize(records, options);
                File.WriteAllText(saveFileDialog.FileName, jsonString);
            }
        }
    }
}