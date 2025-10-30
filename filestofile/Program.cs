using System;
using System.CommandLine;

var output = new Option<FileInfo>(aliases: new[] { "--output", "-o" });
var language = new Option<List<String>>(
    aliases: new[] { "--language", "-l" })
{
    IsRequired = true
};
var note = new Option<bool>(aliases: new[] { "--note", "-n" });
var sort = new Option<String>(
    aliases: new[] { "--sort", "-s" },
    getDefaultValue: () => "name");
var removeEmptyLines = new Option<bool>(
    aliases: new[] { "--remove-empty-lines", "-rel" });
var author = new Option<String>(aliases: new[] { "--author", "-a" });


var rootCommand = new RootCommand("File bundler CLI");
var bundleCommand = new Command("bundle", "files to bundle file");

bundleCommand.AddOption(output);
bundleCommand.AddOption(language);
bundleCommand.AddOption(note);
bundleCommand.AddOption(sort);
bundleCommand.AddOption(author);
bundleCommand.AddOption(removeEmptyLines);

bundleCommand.SetHandler(
    (List<string> language, FileInfo output, bool note, string sort, bool removeEmptyLines, string author) =>
    {
        string path = Directory.GetCurrentDirectory();
        var files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories)
                             .Where(f => !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar)
                                      && !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                                      && !f.Contains(Path.DirectorySeparatorChar + "debug" + Path.DirectorySeparatorChar))
                             .ToArray();

        // סינון לפי שפה
        if (!(language.Count == 1 && language[0].Equals("all", StringComparison.OrdinalIgnoreCase)))
        {
            var lowerLangs = language.Select(l => l.TrimStart('.').ToLower()).ToArray();
            files = files.Where(f => lowerLangs.Any(lang => f.EndsWith("." + lang, StringComparison.OrdinalIgnoreCase))).ToArray();
        }

        // מיון
        files = sort switch
        {
            "type" => files.OrderBy(f => Path.GetExtension(f)).ThenBy(f => Path.GetFileName(f)).ToArray(),
            _ => files.OrderBy(f => Path.GetFileName(f)).ToArray()
        };

        try
        {
            using var writer = new StreamWriter(output.FullName, false, System.Text.Encoding.UTF8);

            if (!string.IsNullOrWhiteSpace(author))
            {
                writer.WriteLine($"// Author: {author}");
                writer.WriteLine();
            }

            foreach (var f in files)
            {
                if (note)
                {
                    string relativePath = Path.GetRelativePath(path, f);
                    writer.WriteLine($"// Source: {relativePath}");
                }

                writer.WriteLine();

                var lines = File.ReadAllLines(f);
                if (removeEmptyLines)
                    lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

                foreach (var line in lines)
                    writer.WriteLine(line);

                writer.WriteLine();
            }

            Console.WriteLine($"✅ Bundle created successfully: {output.FullName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: cannot write to output file. " + ex.Message);
        }

    }, language, output, note, sort, removeEmptyLines, author);

rootCommand.AddCommand(bundleCommand);

// יצירת קובץ rsp
var createRsp = new Command("create-rsp", "Create response file for bundle command");
rootCommand.AddCommand(createRsp);

createRsp.SetHandler(() =>
{
    Console.Write("Select languages (or 'all'): ");
    string languagesInput = Console.ReadLine()?.Trim() ?? "all";

    Console.Write("Include source comments? (yes/no): ");
    string noteInput = Console.ReadLine()?.Trim().ToLower() ?? "no";

    Console.Write("Sort files (name/type, default = name): ");
    string sortInput = Console.ReadLine()?.Trim().ToLower();
    if (string.IsNullOrWhiteSpace(sortInput)) sortInput = "name";

    Console.Write("Remove empty lines? (yes/no): ");
    string removeEmptyInput = Console.ReadLine()?.Trim().ToLower() ?? "no";

    Console.Write("Author name (optional): ");
    string authorInput = Console.ReadLine()?.Trim();

    Console.Write("Output file name: ");
    string outputInput = Console.ReadLine()?.Trim() ?? "bundle.txt";

    var cmdParts = new List<string> {};

    if (!string.IsNullOrWhiteSpace(languagesInput))
        cmdParts.Add($"--language {languagesInput}");

    if (noteInput == "yes" || noteInput == "y")
        cmdParts.Add("--note");

    if (!string.IsNullOrWhiteSpace(sortInput))
        cmdParts.Add($"--sort {sortInput}");

    if (removeEmptyInput == "yes" || removeEmptyInput == "y")
        cmdParts.Add("--remove-empty-lines");

    if (!string.IsNullOrWhiteSpace(authorInput))
        cmdParts.Add($"--author \"{authorInput}\"");

    if (!string.IsNullOrWhiteSpace(outputInput))
        cmdParts.Add($"--output \"{outputInput}\"");

    string fullCommand = string.Join(" ", cmdParts);

    string rspFileName = "bundle-response.rsp";
    File.WriteAllText(rspFileName, fullCommand);

    Console.WriteLine($"✅ Response file created: {rspFileName}");
    Console.WriteLine($"Run it with: dotnet @{rspFileName}");
});

rootCommand.Invoke(args);