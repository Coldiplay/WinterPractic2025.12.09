using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WinterPractic2025._12._09.Model.Classes;
using WinterPractic2025._12._09.Model.Interfaces;

namespace WinterPractic2025._12._09.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityController(HttpClient client) : ControllerBase
    {
        /*
        //private readonly string username = "admin";
        //private readonly string password = "admin";
        //[AllowAnonymous]
        //[HttpGet("[action]")]
        //public async Task<IActionResult> LogIn(string username, string password)
        //{
        //    if (username.Equals(username, StringComparison.OrdinalIgnoreCase)
        //        && password.Equals(password, StringComparison.OrdinalIgnoreCase))
        //    {
        //        Ok($"Вы успешно авторизировались под {username}");
        //    }
        //    else
        //    {
        //        Unauthorized();
        //    }

        //}
        */

        /*
         а также responsible типа IEmployee
IEmployee – интерфейс с свойствами:
•	IdPerson - uint
•	Name - string
•	LastName – string
•	Patronymic – string?
•	Position - string
*/


        private List<Movement> movements = [];
        private List<Employee> employees = [];
        private List<Person> People => [.. employees.Cast<Person>(), .. students.Cast<Person>()];
        private List<Student> students = [];
        private List<Lection> schedule = [];

        [HttpGet("[action]")]
        public async Task<IActionResult> UpdateSchedule()
        {
            var lessons = await client.GetFromJsonAsync<IEnumerable<ILection>>($"Schedule/List?" +
                $"upperDate={DateOnly.FromDateTime(DateTime.Now)}&" +
                $"lowerDate={DateOnly.FromDateTime(DateTime.Now.AddDays(7))}") ?? [];
            schedule.AddRange(lessons.Cast<Lection>());
            return Ok();
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> ReportAttendence(byte lessonNumber)
        {
            Range<DateTime> lessonRange = new Range<DateTime>(TimeLection(lessonNumber, true), TimeLection(lessonNumber, false));

            var timestart = TimeLection(lessonNumber, true);
            var timeend = TimeLection(lessonNumber, false);

            var lessonsNow = schedule.Where(l => l.LectionStartOrder == lessonNumber).ToList();
            
            var presentStudents = new List<uint>();

            foreach (var lesson in lessonsNow)
            {
                var students = this.students.Where(s => s.Group.Id == lesson.GroupNumber);
                foreach (var student in students)
                {
                    var movementsPerson = movements.Where(m => m.PersonId == student.Id && m.CabinetNumber == lesson.CabinetNumber).ToList();
                    if (movementsPerson.Any(m => m.ExitTime is null && m.EnterTime >= new DateTime(DateOnly.FromDateTime(DateTime.Now), new TimeOnly())))
                    {
                        presentStudents.Add(student.StudTicketNumber);
                        continue;
                    }

                    movementsPerson = [.. movementsPerson.Where(m => lessonRange.IsOverlapped(new(m.EnterTime, (DateTime)m.ExitTime!)))];
                    TimeSpan time = TimeSpan.Zero;
                    foreach (var movement in movementsPerson)
                    {
                        time += (DateTime)movement.ExitTime! - movement.EnterTime;
                    }
                    if (time.Minutes >= 40)
                    {
                        presentStudents.Add(student.StudTicketNumber);
                    }
                    
                }
            }

            var response = await client.PutAsJsonAsync($"Attendance/SetPresentStudents?lessonStartOrder={lessonNumber}&dayDate={DateOnly.FromDateTime(DateTime.Now)}", presentStudents);

            var result = response.Content.ReadFromJsonAsync<bool>();

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> LogMovement(uint personId, ushort cabinetNumber)
        {
            if (!People.Any(p => p.Id == personId))
                return Forbid();


            Movement? movement = movements.FirstOrDefault(m => m.PersonId == personId && m.CabinetNumber == cabinetNumber && m.ExitTime is null);
            if (movement is null)
            {
                movement = new Movement(personId, cabinetNumber, DateTime.Now);
                movements.Add(movement);
            }
            else
                movement.ExitTime = DateTime.Now;

            if (!employees.Any(e => e.Id == personId))
            {
                var test = await client.PutAsJsonAsync<Movement>("Security/SetResponsibleForCabinet", movement) ?? throw new Exception();
            }

            return Ok();
        }


        [HttpGet("[action]")]
        public async Task<StudentDTO> GetStudentInfo(uint orderId)
        {
            var student = await client.GetFromJsonAsync<StudentDTO>($"Students/{orderId}");
            return student!;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> ReportMovements()
        {
            var response = await client.PutAsJsonAsync<IEnumerable<IMovement>>("Security/MovementReport", movements);
            var result = await response.Content.ReadFromJsonAsync<bool>();
            return Ok(result);
        }



        private static DateTime TimeLection(byte lectionNumOrder, bool start, Dictionary<byte, (byte, byte)>? lectionsDurations = null, TimeOnly? startDayTime = null, DateOnly? day = null)
        {
            day ??= DateOnly.FromDateTime(DateTime.Now);
            if (startDayTime is null)
            {
                var startOfDay = new TimeOnly(8, 30);
                startDayTime = ((DateOnly)day).DayOfWeek == DayOfWeek.Monday ? startOfDay.AddMinutes(40) : startOfDay;
            }



            DateTime lectionDateTime = new DateTime((DateOnly)day, (TimeOnly)startDayTime);

            lectionsDurations ??= lectionDateTime.DayOfWeek == DayOfWeek.Monday ?
                new Dictionary<byte, (byte, byte)> { { 1, (120, 10) }, { 2, (120, 30) }, { 3, (120, 10) }, { 4, (120, 10) }, { 5, (120, 20) }, { 6, (120, 10) }, { 7, (120, 0) } }
                : new Dictionary<byte, (byte, byte)> { { 1, (120, 10) }, { 2, (120, 30) }, { 3, (120, 50) }, { 4, (120, 20) }, { 5, (120, 10) }, { 6, (120, 0) } };//, { 7, (120, 0) } };

            for (byte i = 1; i < lectionNumOrder; i++)
            {
                var tuple = lectionsDurations[i];
                lectionDateTime = lectionDateTime.AddMinutes(tuple.Item1 + tuple.Item2);
            }
            if (start)
                lectionDateTime = lectionDateTime.AddMinutes(-lectionsDurations[lectionNumOrder].Item2);


            return lectionDateTime;
        }
    }
}
