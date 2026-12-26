// Makes the songs and numbers that the tests of Shvlchck.Music compare the engine with. Run it again only when the editor's
// sound or its file format changes on purpose. The editor's repository stays as it is: use a copy of it.
//
//   $env:EditorFolder = "<full path of the copy>"
//   dotnet run -c Release --project tools/Shvlchck.SongReferences -- tests/Shvlchck.Music.Tests/References
using Shvlchck.SongReferences;

if (args is not [string folder])
{
    Console.Error.WriteLine("Name the folder for the files, which is tests/Shvlchck.Music.Tests/References.");
    return 1;
}

Directory.CreateDirectory(folder);
SampleReferences.Write(folder);
PlayerReferences.Check(folder);
ChangeReferences.Write(folder);
ArrangementReferences.Write(folder);
return 0;
