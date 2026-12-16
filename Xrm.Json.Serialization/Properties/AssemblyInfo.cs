using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("Xrm.Json.Serialization")]
[assembly: AssemblyDescription("Compact JSON serialization for Microsoft Dynamics 365/CRM/Dataverse entities")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("ImranAkram")]
[assembly: AssemblyProduct("Xrm.Json.Serialization")]
[assembly: AssemblyCopyright("Copyright © 2026")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The test project asserts that the converters share one XrmContractResolver instance
// rather than allocating a cold-cache one per call. That is an implementation detail, so
// the type stays internal and the tests are let in instead.
[assembly: InternalsVisibleTo("Xrm.Json.Serialization.Tests")]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("19d18e8d-e967-4cbe-8822-617bd1feeaa4")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version
//      Build Number
//      Revision
//
// You can specify all the values or you can default the Build and Revision Numbers
// by using the '*' as shown below:
// [assembly: AssemblyVersion("1.0.*")]
[assembly: AssemblyVersion("2.0.0.0")]
// AssemblyVersion stays fixed so consumers never need new binding redirects.
// AssemblyFileVersion and AssemblyInformationalVersion are stamped from the release
// tag by .github/workflows/publish-nuget.yml; the values here are local-build defaults.
[assembly: AssemblyFileVersion("2.0.0.0")]
[assembly: AssemblyInformationalVersion("2.0.0.0")]
