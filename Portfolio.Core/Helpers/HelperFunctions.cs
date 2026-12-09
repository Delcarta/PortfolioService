using System;
using System.Collections.Generic;
using System.Text;

namespace Portfolio.Core.Helpers
{
	public static class HelperFunctions
	{
		public static bool BeAValidUrl(string? url)
		{
			return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
				   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
		}
	}
}
