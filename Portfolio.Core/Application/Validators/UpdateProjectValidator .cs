using FluentValidation;
using Portfolio.Core.Application.Handlers;
using Portfolio.Core.Helpers;

namespace Portfolio.Core.Application.Features.Projects;

public class UpdateProjectValidator : AbstractValidator<UpdateProjectRequest>
{
	public UpdateProjectValidator()
	{
		RuleFor(x => x.Title)
			.NotEmpty().WithMessage("Project title is required.")
			.MaximumLength(150).WithMessage("Title cannot exceed 150 characters.");

		RuleFor(x => x.Description)
			.NotEmpty().WithMessage("Project description is required.")
			.MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

		RuleFor(x => x.RepoUrl)
			.MaximumLength(500)
			.Must(HelperFunctions.BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.RepoUrl))
			.WithMessage("RepoUrl must be a valid HTTP or HTTPS URL.");

		RuleFor(x => x.LiveUrl)
			.MaximumLength(500)
			.Must(HelperFunctions.BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.LiveUrl))
			.WithMessage("LiveUrl must be a valid HTTP or HTTPS URL.");

		RuleFor(x => x.ImageUrl)
			.MaximumLength(500)
			.Must(HelperFunctions.BeAValidUrl).When(x => !string.IsNullOrWhiteSpace(x.ImageUrl))
			.WithMessage("ImageUrl must be a valid HTTP or HTTPS URL.");

		RuleForEach(x => x.Tags)
			.NotEmpty().WithMessage("Tags cannot be blank.")
			.MaximumLength(50).WithMessage("Each tag must be 50 characters or fewer.")
			.When(x => x.Tags is not null);
	}
}
