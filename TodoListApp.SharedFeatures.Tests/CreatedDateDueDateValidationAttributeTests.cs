using System.Globalization;
using TodoListApp.SharedFeatures.Validation.Attributes;

namespace TodoListApp.SharedFeatures.Tests;

public class CreatedDateDueDateValidationAttributeTests
{
    [Theory]
    [TestCase("2023-01-01", "2023-01-02", true)] // Valid case: Created <= Due
    [TestCase("2023-01-02", "2023-01-01", false)] // Invalid case: Created > Due
    [TestCase("2023-01-01", "2023-01-01", true)] // Equal case: Created == Due
    public void DueDateGreaterOrEqualToCreatedDateIsValidTest(string createdDateString, string dueDateString, bool expectedResult)
    {
        // Arrange
        var createdDate = DateTime.Parse(createdDateString, CultureInfo.InvariantCulture);
        var dueDate = DateTime.Parse(dueDateString, CultureInfo.InvariantCulture);

        var a = new
        {
            Created = createdDate,
            Due = dueDate,
        };

        var validation = new DueDateGreaterOrEqualThanCreatedDateAttribute("Created", "Due");

        // Act
        var result = validation.IsValid(a);

        // Assert
        Assert.That(result, Is.EqualTo(expectedResult));
    }
}
