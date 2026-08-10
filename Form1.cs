using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Octokit;
using GenerativeAI;
using System.IO;
using System.Runtime.CompilerServices;


namespace FeSaree3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        static async Task<bool> IsRepositoryExists(GitHubClient client, string owner, string repoName)
        {
            try
            {
                var repo = await client.Repository.Get(owner, repoName);
                return true;
            }
            catch (NotFoundException)
            {
                return false;
            }
        }


        static async Task<bool> IsExsit(GitHubClient client, string owner, string repoName)
        {
            if (await IsRepositoryExists(client, owner, repoName))
            {
                return true;
            }
            return false;
        }

        static string GetCodeFromcsFile(string Path)
        {
            string[] allCsFiles = Directory.GetFiles(Path, "*.*", SearchOption.AllDirectories);
            string Code = "";
            foreach (string file in allCsFiles)
            {
                if (file.EndsWith("Designer.cs") || file.EndsWith("AssemblyInfo.cs") ||
                    file.Contains(@"\bin\") || file.Contains(@"\obj\") || file.Contains(@"\.vs\") ||
                    file.EndsWith(".png") || file.EndsWith(".ico") || file.EndsWith(".jpg") ||
                    file.EndsWith(".exe") || file.EndsWith(".dll") || file.EndsWith(".zip")) { continue; }

                Code += File.ReadAllText(file);
            }

            return Code;
        }

        static async Task<Repository> Stag1LoginAccount(GitHubClient gitHubClient, string token, string PathofProject, string RepoName)
        {

            string UserName = "";
            try
            {
                var user = await gitHubClient.User.Current();

                UserName = user.Login;
            }
            catch (Octokit.AuthorizationException) 
            {
                MessageBox.Show("This Token Is Not Valied Pleas Enter the Anthoer One", "Erorr!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            if (await IsExsit(gitHubClient, UserName, RepoName))
            {
                MessageBox.Show("this Repo Is Exsits But It Now Uploaded You Data in This Repo!", "Erorr!", MessageBoxButtons.OK, MessageBoxIcon.Error);

                var exsitingRepo = await gitHubClient.Repository.Get(UserName, RepoName);

                return exsitingRepo;
            }

            else
            {
                var newRepoRequest = new NewRepository(RepoName)
                {
                    Private = false
                };

                var newRepo = await gitHubClient.Repository.Create(newRepoRequest);

                return newRepo;
            }

        }

        static async Task<string> GneratePromt(string Key, string Path)
        {
            string Prompt = $@"
Act as a Senior Software Engineer. I have a C# project. 
Read the following source code and write a professional, concise README.md content.

--- PROJECT SOURCE CODE ---
{GetCodeFromcsFile(Path)}
-------------------------

Instructions:
1. Provide a professional overview (1-2 sentences).
2. List 3 key features based on the logic you see in the code.
3. Mention it's built with C#, .NET, and Windows Forms.
4. Keep it concise, professional, and strictly formatted.
5. Return ONLY the raw markdown text without code blocks (no ```).
";
            var Model = new GenerativeModel(Key, "gemini-3-flash-preview");
            var response = await Model.GenerateContentAsync(Prompt);
            return response.Text;

        }

         async Task GenerateReadmeWithGemini(string ReadMe, string ApiKey, string UserName, string RepoName)
        {
            string Projectname = "GussNumber";
            string repoUrl = $"https://github.com/{UserName}/{RepoName}";
            string prompt = "Act as a professional Tech Content Creator and LinkedIn Growth Expert." +
                " \r\nI will provide you with the README content of my C# project." +
                " \r\nPlease write an engaging, professional, and catchy LinkedIn post based on it." +
                $"\r\n\r\n--- README CONTENT ---\r\n {ReadMe} \r\n----------------------\r\n\r\nStrict Instructions for the LinkedIn Post:" +
                "\r\n1. Hook the reader in the first line (start with a strong technical challenge or an exciting result, avoid boring openings like \"I built a project\")." +
                "\r\n2. Briefly explain what the project does and the core problem it solves (in a conversational, storytelling tech tone)." +
                "\r\n3. Mention that it's built using C#, .NET, and Windows Forms." +
                "\r\n4. Keep the paragraphs short, clean, and easy to read on mobile." +
                "\r\n5. Add 4-5 relevant and professional hashtags at the end (e.g., #CSharp #DotNet #SoftwareEngineering #WindowsForms #Developer)." +
                $"\r\n6. Include the GitHub repository link ({repoUrl}) naturally at the very end of the post, right after a short call-to-action inviting developers to check it out." +
                "\r\n7. Return ONLY the final text of the LinkedIn post without markdown code block wrappers.";

            MessageBox.Show("اتقل شوية لحد ما يكتبلك البوست الي هتنشروا ولا انتا عايز كل حاجه ب الساهل شوية صبر ");

            try
            {
                var Model = new GenerativeModel(ApiKey, "gemini-3-flash-preview");

                var response = await Model.GenerateContentAsync(prompt);

                notifyIcon1.Icon = SystemIcons.Application;
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                notifyIcon1.BalloonTipTitle = "Done";
                notifyIcon1.BalloonTipText = "Click Her To Go To Linkedn in";
                notifyIcon1.ShowBalloonTip(10000);

                Clipboard.SetText(response.Text);
            }
            catch (Exception) 
            {
                MessageBox.Show("لامؤخذة عندي انا دي ");

            }
        }
        private void Txt_GitHupToken_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(Txt_GitHupToken.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Txt_GitHupToken, "it Have Value Here!");
            }
            else 
            {
                e.Cancel = false;
            }
        }

        private void Txt_GGeminiAPIKey_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(Txt_GGeminiAPIKey.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Txt_GGeminiAPIKey, "it Have Value Here!");
            }
            else
            {
                e.Cancel = false;
            }
        }

        private void Txt_RepoName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(Txt_RepoName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Txt_RepoName, "it Have Value Here!");
            }
            else
            {
                e.Cancel = false;
            }
        }

        private void Txt_Path_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(Txt_Path.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Txt_Path, "it Have Value Here!");
            }
            else
            {
                e.Cancel = false;
            }
        }

        private async Task<Repository> CreatNewRepo(string ApiKey,string PathofProject,string readmeText,string token, GitHubClient gitHubClient,string RepoName) 
        {
            try
            {
                readmeText = await GneratePromt(ApiKey, PathofProject);
            }
            catch (Exception)
            {
                MessageBox.Show("اييي كل ده هو انا ساحر يعم ولا اي استهدي بالله كده وهات فايل اصغر من ده ", "عبط برمجي", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            Repository Repo = await Stag1LoginAccount(gitHubClient, token, PathofProject, RepoName);

            if (Repo == null)
            {
                return null;
            }
            try
            {
                var CratNewreadmeRequste = new CreateFileRequest("Add README.md ", readmeText, "main");
                await gitHubClient.Repository.Content.CreateFile(Repo.Id, "README.md", CratNewreadmeRequste);

            }
            catch (ApiValidationException)
            {

                richTextBox1.AppendText("This File is Allrdy Exsit (Skiped)");
            }

            return Repo;
        }

        private async void UploadFiles(string PathofProject,Repository Repo, GitHubClient gitHubClient, string ApiKey, string readmeText,string RepoName) 
        {
            int LoaedFile = 0;
            int TotalFile = 0;
            string[] files = System.IO.Directory.GetFiles(PathofProject, "*.*", System.IO.SearchOption.AllDirectories);

            var validFiles = files.Where(file =>
           !file.Contains(@"\bin\") &&
           !file.Contains(@"\obj\") &&
           !file.Contains(@"\.vs\") &&
           !file.EndsWith(".png") &&
           !file.EndsWith(".ico") &&
           !file.EndsWith(".jpg")
                  ).ToArray();
            TotalFile = validFiles.Length;

            foreach (string file in files)
            {
                if (file.Contains(@"\bin\") || file.Contains(@"\obj\") || file.Contains(@"\.vs\") ||
                     file.EndsWith(".png") || file.EndsWith(".ico") || file.EndsWith(".jpg"))
                {
                    continue;
                }

                string relativePath = file.Substring(PathofProject.Length).Trim('\\', '/');
                relativePath = relativePath.Replace(@"\", "/");//to Convert To Linux Path to UpLoad TO GotHup

                string fileContent = System.IO.File.ReadAllText(file);

                var CratNewRequste = new CreateFileRequest($"Add {relativePath}", fileContent, "main");
                try
                {
                    await gitHubClient.Repository.Content.CreateFile(Repo.Id, relativePath, CratNewRequste);
                    richTextBox1.AppendText("Uploaded: " + relativePath + "\n");
                    LoaedFile++;
                }
                catch (ApiValidationException)
                {
                    richTextBox1.AppendText($"Already exists (Skipped): {relativePath}\n");
                }

                progressBar1.Value = (int)(((float)LoaedFile / TotalFile) * 100);
                label1.Text = progressBar1.Value.ToString() + "%";
                System.Windows.Forms.Application.DoEvents();
            }

            await GenerateReadmeWithGemini(readmeText, ApiKey, Repo.Owner.Login, RepoName);
        }
        private async Task Upload() 
        {
           

            GitHubClient gitHubClient;

            string ApiKey = Txt_GGeminiAPIKey.Text;

            string token = Txt_GitHupToken.Text;
            string RepoName = Txt_RepoName.Text;
            string PathofProject = Txt_Path.Text;

            ProductHeaderValue productHeader = new ProductHeaderValue("My_UpLoad_Project");

            gitHubClient = new GitHubClient(productHeader);
            gitHubClient.Credentials = new Credentials(token);

            string readmeText = "";

            Repository Repo =await CreatNewRepo(ApiKey, PathofProject, readmeText, token, gitHubClient, RepoName);
            string[] files = System.IO.Directory.GetFiles(PathofProject, "*.*", System.IO.SearchOption.AllDirectories);


            UploadFiles(PathofProject, Repo, gitHubClient, ApiKey, readmeText, RepoName);
           
        }
        private async void btn_Start_Click(object sender, EventArgs e)
        {
             await Upload();
        }

        private void btn_Browse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog()) 
            {
                folderBrowserDialog.Description = "Selecte the Project Folder!";

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK) 
                {
                    Txt_Path.Text = folderBrowserDialog.SelectedPath;
                }
            }
        }

    
        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = string.Empty;
            progressBar1.Value = 0;
            label1.Text="0%";
            Txt_RepoName.Text = "";
            Txt_GGeminiAPIKey.Text = "";
            Txt_GitHupToken.Text = "";
            Txt_LinkedIn.Text = "";
            Txt_Path.Text = "";
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = false;
        }

        private void notifyIcon1_BalloonTipClicked(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Txt_LinkedIn.Text);

        }
    }
}
