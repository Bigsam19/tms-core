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