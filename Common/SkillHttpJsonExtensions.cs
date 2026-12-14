// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

#if NET10_0_OR_GREATER
using Microsoft.Extensions.DependencyInjection;

namespace AzureCognitiveSearch.PowerSkills.Common
{
    public static class SkillHttpJsonExtensions
    {
        public static void AddSkillHttpJson(this IServiceCollection services)
        {
            // IActionResult uses MVC formatters, not the Functions worker serializer.
            // Json.NET preserves the JObject/JArray values produced by skills.
            services.AddMvc().AddNewtonsoftJson();
        }
    }
}
#endif
