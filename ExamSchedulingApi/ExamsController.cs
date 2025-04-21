using ExamBooking.BusinessLogic;
using Microsoft.AspNetCore.Mvc;
using ExamBooking.BusinessLogic.Users;

[ApiController]
[Route("api/[controller]")]
public class ExamsController : ControllerBase
{
    private readonly ExamManager _examManager;

    public ExamsController(ExamManager examManager)
    {
        _examManager = examManager;
    }

    // [HttpGet]
    // public IActionResult GetAllExams()
    // {
    //     return Ok(_examManager.GetAllExams());
    // }

    [HttpGet("{id}")]
    public IActionResult GetExam(int id)
    {
        var exam = _examManager.GetExamById(id);
        return exam != null ? Ok(exam) : NotFound();
    }

    [HttpPost]
    public IActionResult CreateExam([FromBody] ExamRequest request)
    {
        var exam = new Exam(
            request.ExamID, request.EventTitle, request.EventDescription,
            request.Date, request.StartTime, request.EndTime,
            request.TeacherId, request.RoomId);

        _examManager.CreateExam(exam);
        return CreatedAtAction(nameof(GetExam), new { id = exam.ExamID }, exam);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateExam(int id, [FromBody] ExamRequest request)
    {
        var existingExam = _examManager.GetExamById(request.ExamID);
        if (existingExam == null) return NotFound();

        existingExam.EventTitle = request.EventTitle;
        existingExam.EventDescription = request.EventDescription;
        existingExam.Date = request.Date;
        existingExam.StartTime = request.StartTime;
        existingExam.EndTime = request.EndTime;
        existingExam.RoomId = request.RoomId;

        _examManager.UpdateExam(existingExam);
        return NoContent();
    }

    // [HttpDelete("{id}")]
    // public IActionResult DeleteExam(int id)
    // {
    //     bool deleted = _examManager.DeleteExam(id);
    //     return deleted ? NoContent() : NotFound();
    // }

    [HttpPost("{examId}/attendees/{userId}")]
    public IActionResult AddAttendee(int examId, int userId)
    {
        var student = new Student { UserID = userId };
        bool added = _examManager.AddAttendee(examId, student);
        return added ? Ok() : BadRequest();
    }

    [HttpDelete("{examId}/attendees/{userId}")]
    public IActionResult RemoveAttendee(int examId, int userId)
    {
        var student = new Student { UserID = userId };
        bool removed = _examManager.RemoveAttendee(examId, student);
        return removed ? NoContent() : NotFound();
    }
}

public record ExamRequest(
    int ExamID, string EventTitle, string EventDescription,
    DateTime Date, DateTime StartTime, DateTime EndTime,
    int TeacherId, int? RoomId);