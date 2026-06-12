// ===== Exercise 1: Null Safety =====

// Uncomment these two lines to SEE the compiler warnings CS8600 and CS8602
// string region = null;              // warning CS8600: null into non-nullable type
// Console.WriteLine(region.ToUpper()); // warning CS8602: dereference of possibly null reference

// Safe version below — declared as nullable with '?'
string? region = null;

// '?.' — null-conditional: if region is null, ToUpper() never runs, no crash
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}"); // prints blank

// '??' — null-coalescing: provides fallback if null
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}"); // prints Unassigned

// '??=' — assign only if currently null
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}"); // prints Addis Ababa

// Basic TMS variables
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m; // 'm' = decimal literal
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");


// ===== Exercise 2: Decimal vs Double (the 0.03 Birr bug) =====

// THE BUG: double is binary floating-point, cannot represent 0.99 exactly
double grantPerStudentDouble = 1999.99;
double totalAllocationDouble = grantPerStudentDouble * 100_000;
Console.WriteLine($"Total allocated (double): {totalAllocationDouble}");
// Output will show drift, e.g. 199999000.00000003

// THE FIX: decimal is base-10, exact for money
decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");
// Output: exactly 199999000.00, no drift


// ===== Exercise 3: Records — Immutability =====

var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine(enrollment);

// Uncomment to SEE the compiler error — init-only property cannot be reassigned
// enrollment.CourseCode = "HACKED"; // ERROR: CS8852 init-only setter

// 'with' expression — creates a NEW record, original untouched
var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine(corrected);

// Value equality — same data = equal, even though different objects
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}"); // True


// ===== Exercise 3 Part 2: Course — field keyword validation =====

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

// Invalid capacity — setter throws because of validation in 'field' keyword
try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// Invalid title — setter throws on empty/whitespace
try
{
    course.Title = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}


// ===== Exercise 3 Part 3: Student — validated properties =====

var s = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

// Uncomment any of these to SEE the validation throw:
// new Student { Id = "S2", Name = "", Age = 20, GPA = 3.0m };       // empty name -> ArgumentException
// new Student { Id = "S3", Name = "Test", Age = 12, GPA = 3.0m };   // age out of range -> ArgumentOutOfRangeException
// new Student { Id = "S4", Name = "Test", Age = 20, GPA = 5.0m };   // GPA out of range -> ArgumentOutOfRangeException


// ===== Exercise 3B: Interfaces — polymorphic grading =====

void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Report ---");
    foreach (var item in assessments)
    {
        // .CalculateGrade() called without knowing if item is a Quiz or LabAssignment
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}

IGradable[] cohortAssessments = [
    new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },
    new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore = 85m }
];

PrintGradeReport(cohortAssessments);

// ===== Exercise 4: Guard Clauses & Pattern Matching =====

var service = new EnrollmentService();

// Test 1: Valid registration
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
var enrollResult = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {enrollResult.StudentId} in {enrollResult.CourseCode}");

// Test 2: Null student should throw
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"Guard caught: {ex.ParamName}");
}

// Test 3: Full course should throw
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 };
fullCourse.EnrolledCount = 1;
try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Business rule: {ex.Message}");
}

// ===== Exercise 5: Collections & LINQ =====

List<Student> students = [
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m },
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m },
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m },
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m },
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m },
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m }
];

// Honors leaderboard: GPA >= 3.5, sorted descending, names only
var leaderboard = students
    .Where(s => s.GPA >= 3.5m)
    .OrderByDescending(s => s.GPA)
    .Select(s => s.Name)
    .ToList();

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");
foreach (var name in leaderboard)
{
    Console.WriteLine($"- {name}");
}

// Class average GPA
decimal averageGpa = students.Average(s => s.GPA);
Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");

// Group by academic standing
var standingGroups = students
    .GroupBy(s => s.GPA switch
    {
        >= 3.5m => "Honors",
        >= 2.5m => "Good Standing",
        >= 2.0m => "Probation",
        _ => "Academic Warning"
    });

Console.WriteLine("\n--- Academic Standing Report ---");
foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    foreach (var e in group)
    {
        Console.WriteLine($"  {e.Name} GPA: {e.GPA}");
    }
}

// Spread operator — merge arrays and append a value
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses = [.. backendCourses, .. frontendCourses, "Capstone"];

Console.WriteLine($"\nFull curriculum: {string.Join(", ", allCourses)}");