using Microsoft.AspNetCore.Razor.TagHelpers;
using MVCLearning.Models;

namespace MVCLearning.TagHelpers
{
    [HtmlTargetElement("student-card")] // This is your custom tag
    public class StudentCardTagHelper : TagHelper
    {
        // Property to pass the student model
        public Student Student { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div"; // Render as <div>
            output.Attributes.SetAttribute("class", "card mb-2 shadow-sm");

            var content = $@"
                <div class='card-body'>
                    <h5 class='card-title'>{Student.Name}</h5>
                    <p class='card-text'>Age: {Student.Age}</p>
                    <p class='card-text'>Email: {Student.Email}</p>
                    <p class='card-text'>Enrolled: {Student.EnrollmentDate:yyyy-MM-dd}</p>
                </div>";

            output.Content.SetHtmlContent(content);
        }
    }
}
