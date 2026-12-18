using System.Diagnostics;
using System.Text;
using System.Text.Json;
using GameGuide.Web.Models;

namespace GameGuide.Web.Repositories
{
    public class CodexRepository : ICodexRepository
    {
        IConfiguration configuration;

        public CodexRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public CodexResult? Analyse(IFormFile file)
        {
            // 1. Temporary files: a copy of the uploaded image + the file Codex writes its answer to
            var tempFolder = Path.GetTempPath();
            var imagePath = Path.Combine(tempFolder, Guid.NewGuid() + Path.GetExtension(file.FileName));
            var answerPath = Path.Combine(tempFolder, Guid.NewGuid() + ".json");

            try
            {
                using (var stream = File.Create(imagePath))
                {
                    file.CopyTo(stream);
                }

                // 2. The prompt and schema we tested in Phase 4 (copied next to the app on build)
                var codexFolder = Path.Combine(AppContext.BaseDirectory, "Codex");
                var prompt = File.ReadAllText(Path.Combine(codexFolder, "prompt.txt"));
                var schemaPath = Path.Combine(codexFolder, "schema.json");

                // 3. The same command as in the terminal
                var startInfo = new ProcessStartInfo
                {
                    FileName = configuration["Codex:Path"] ?? "codex",
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    StandardInputEncoding = new UTF8Encoding(false),
                    CreateNoWindow = true,
                    WorkingDirectory = tempFolder
                };
                startInfo.ArgumentList.Add("exec");
                startInfo.ArgumentList.Add("-");
                startInfo.ArgumentList.Add("--skip-git-repo-check");
                startInfo.ArgumentList.Add("--ephemeral");
                startInfo.ArgumentList.Add("--ignore-user-config");
                startInfo.ArgumentList.Add("-s");
                startInfo.ArgumentList.Add("read-only");
                startInfo.ArgumentList.Add("--output-schema");
                startInfo.ArgumentList.Add(schemaPath);
                startInfo.ArgumentList.Add("-o");
                startInfo.ArgumentList.Add(answerPath);
                startInfo.ArgumentList.Add("-i");
                startInfo.ArgumentList.Add(imagePath);

                // 4. Start Codex, send the prompt through standard input, wait for it to finish
                using (var process = Process.Start(startInfo))
                {
                    if (process == null)
                        return null;

                    process.StandardInput.Write(prompt);
                    process.StandardInput.Close();

                    if (!process.WaitForExit(120000)) // 2 minutes max
                    {
                        process.Kill(true);
                        return null;
                    }

                    if (process.ExitCode != 0 || !File.Exists(answerPath))
                        return null;
                }

                // 5. Read the JSON answer and turn it into a CodexResult object
                var json = File.ReadAllText(answerPath, Encoding.UTF8);
                return JsonSerializer.Deserialize<CodexResult>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception)
            {
                // Codex is not installed, not signed in, or returned something unreadable
                return null;
            }
            finally
            {
                // 6. Always clean up the temporary files
                if (File.Exists(imagePath)) File.Delete(imagePath);
                if (File.Exists(answerPath)) File.Delete(answerPath);
            }
        }
    }
}