using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Shared.Models.UIComponentModels
{

    public class FieldLookup
    {
        public string ModuleKey { get; set; } = "";
        public string ValueKey { get; set; } = "";
        public string TextKey { get; set; } = "";

    }
    public class DataFields
    {
        public string Key { get; set; } = "";
        public string Label { get; set; } = "";
        public string Placeholder { get; set; } = "";
        public string Type { get; set; } = "Text";
        public bool ShowInGrid { get; set; } = true;
        public bool ShowInForm { get; set; } = true;
        public int? Layout { get; set; }
        public bool Required { get; set; }
        public bool ReadOnly { get; set; }
        public FieldLookup Lookup { get; set; }
        public List<SelectOption>? Options { get; set; }
    }

    public record SelectOption(string Value, string Text);

    public class Endpoints
    {
        public string List { get; set; } = "";      // GET    api/organisations
        public string Get { get; set; } = "";       // GET    api/organisations/{id}
        public string Create { get; set; } = "";    // POST   api/organisations
        public string Update { get; set; } = "";    // PUT    api/organisations/{id}
        public string Delete { get; set; } = "";
    }

    public class CrudModes
    {
        public string List { get; set; } = "";
        public string GetById { get; set; } = "";
        public string Create { get; set; } = "";
        public string Update { get; set; } = "";
        public string Delete { get; set; } = "";
    }

    public class ModuleDefinition
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string PluralName { get; set; } = "";
        public Type? Schema { get; set; }
        public int Layout { get; set; } = 6;
        public Type? Page {get; set;}
        public CrudModes? Cruds { get; set; } = new();
        public string Endpoint { get; set; } = "";
        public List<DataFields> DataFields { get; set; } = new();
    }

}
