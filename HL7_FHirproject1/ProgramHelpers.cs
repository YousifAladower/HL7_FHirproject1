using Hl7.Fhir.Model;
using Hl7.Fhir.Rest;
using System;

internal static class ProgramHelpers
{
    private const string _fhirconst = "https://hapi.fhir.org/baseR4";

    /* private static async Task<Patient> Main(string[] args)
     {
         FhirClient fhirClient = new FhirClient(_fhirconst);
         Bundle patientBundle = await fhirClient.SearchAsync<Patient>();

         Console.WriteLine($"Total: {patientBundle.Entry.Count}");
         Console.ReadKey();
     }*/
    private static void Main(string[] args)
    {
        FhirClient fhirClient = new FhirClient(_fhirconst);
        Bundle patientBundle = fhirClient.Search<Patient>(new string[] { "name=yousif" });

        // Console.WriteLine($"Total: {patientBundle.ToList()}");


        foreach (Bundle.EntryComponent entry in patientBundle.Entry)
        {
            Console.WriteLine($"fullUri: {entry.FullUrl} ::: {entry.Resource}");
            if (entry.Resource != null)
            {
                Patient pat = (Patient)entry.Resource;
                Console.WriteLine($"ID:{pat.Id}");
                if (pat.Name.Count > 0)
                {
                    Console.WriteLine($"Name:{pat.Name[0].ToString()}");
                }

            }

        }
        Console.ReadKey();

    }
}