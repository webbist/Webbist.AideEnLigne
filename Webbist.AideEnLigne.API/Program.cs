// Copyright (C) 2025 Webbist
//
// This program is free software; you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation; version 2 of the License.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program; if not, see <https://www.gnu.org/licenses/old-licenses/gpl-2.0.html>.

using System.Text.Json.Serialization;
using Microsoft.AspNetCore.OData;
using Webbist.AideEnLigne.API.Security;
using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Model;
using Webbist.AideEnLigne.Services;
using Webbist.AideEnLigne.Services.Files;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://*:5284");

builder.Services.AddServices();
builder.Services.AddSingleton<IAttachmentStore>(new AttachmentStore(Path.Combine(builder.Environment.ContentRootPath, "uploads")));
builder.Services.AddModel();
builder.Services.AddData(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters
                .Add(new JsonStringEnumConverter());
        })
    .AddOData(options =>
        {
            options.Select()
                .Filter()
                .OrderBy()
                .Expand()
                .SetMaxTop(100);
        });
builder.Services.AddRouting(r => r.LowercaseUrls = true);

// Le site web est le seul client de l'API et l'appelle de serveur à serveur : aucun navigateur, donc aucun CORS.
builder.Services.AddOptions<ApiKeyOptions>()
    .BindConfiguration(ApiKeyOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Swagger (développement seulement) reste avant la clé d'API ; tout le reste l'exige.
app.UseMiddleware<ApiKeyMiddleware>();
app.UseAuthorization();
app.MapControllers();
app.UseHttpsRedirection();

app.Run();
