using FluentValidation;
using static Portfolio.Api.Endpoints.AuthEndpoints;

namespace Portfolio.Api.Common
{
	public class LoginRequestValidator : AbstractValidator<LoginRequest>
	{
		public LoginRequestValidator()
		{
			RuleFor(x => x.Username)
				.NotEmpty().WithMessage("Username is required.")
				.MaximumLength(100).WithMessage("Username cannot exceed 100 characters.");

			RuleFor(x => x.Password)
				.NotEmpty().WithMessage("Password is required.")
				.MaximumLength(200).WithMessage("Password cannot exceed 200 characters.");
		}
	}
}
