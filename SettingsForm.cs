using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace VRCollapse;

internal sealed class SettingsForm : Form
{
    private readonly NumericUpDown widthInput;
    private readonly NumericUpDown heightInput;
    private readonly ComboBox languageInput;
    private readonly Label widthLabel;
    private readonly Label heightLabel;
    private readonly Label languageLabel;
    private readonly Label appNameLabel;
    private readonly Label versionLabel;
    private readonly Label versionValueLabel;
    private readonly Button checkUpdateButton;
    private readonly Button closeButton;
    private readonly Action<AppSettings> applyAndSave;
    private readonly CancellationTokenSource updateCheckCancellation = new();
    private bool initialized;

    public AppSettings Settings { get; private set; }

    public SettingsForm(AppSettings currentSettings, Action<AppSettings> applyAndSave)
    {
        this.applyAndSave = applyAndSave;
        Settings = new AppSettings
        {
            Width = currentSettings.Width,
            Height = currentSettings.Height,
            Language = AppLanguage.NormalizeCode(currentSettings.Language)
        };

        Size = new Size(390, 370);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        widthLabel = new Label
        {
            Location = new Point(20, 25),
            Size = new Size(110, 25)
        };

        widthInput = new NumericUpDown
        {
            Location = new Point(145, 22),
            Size = new Size(200, 25),
            Minimum = 100,
            Maximum = 7680,
            Value = currentSettings.Width
        };

        heightLabel = new Label
        {
            Location = new Point(20, 65),
            Size = new Size(110, 25)
        };

        heightInput = new NumericUpDown
        {
            Location = new Point(145, 62),
            Size = new Size(200, 25),
            Minimum = 100,
            Maximum = 4320,
            Value = currentSettings.Height
        };

        languageLabel = new Label
        {
            Location = new Point(20, 105),
            Size = new Size(110, 25)
        };

        languageInput = new ComboBox
        {
            Location = new Point(145, 102),
            Size = new Size(200, 25),
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = AppLanguage.Options.ToArray(),
            DisplayMember = nameof(LanguageOption.DisplayName),
            ValueMember = nameof(LanguageOption.Code),
            SelectedValue = Settings.Language
        };

        // About は設定欄に合流する: アプリ名、バージョン、アップデート確認ボタン
        appNameLabel = new Label
        {
            Location = new Point(20, 140),
            Size = new Size(325, 25),
            Font = new Font(Font, FontStyle.Bold),
            Text = "VRCollapse"
        };

        versionLabel = new Label
        {
            Location = new Point(20, 170),
            Size = new Size(110, 25)
        };

        versionValueLabel = new Label
        {
            Location = new Point(145, 170),
            Size = new Size(200, 25),
            Text = UpdateChecker.CurrentVersionText
        };

        checkUpdateButton = new Button
        {
            Location = new Point(145, 200),
            Size = new Size(200, 30),
            FlatStyle = FlatStyle.Flat
        };

        closeButton = new Button
        {
            Location = new Point(255, 255),
            Size = new Size(90, 30),
            FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.OK
        };

        // Save ボタンは置かず、変更したらすぐ反映して設定ファイルへ保存する
        widthInput.ValueChanged += (_, _) => ApplyAndSave();
        heightInput.ValueChanged += (_, _) => ApplyAndSave();

        languageInput.SelectedValueChanged += (_, _) =>
        {
            ApplyLanguage(AppLanguage.GetText(SelectedLanguage));
            ApplyAndSave();
        };

        checkUpdateButton.Click += async (_, _) => await CheckForUpdatesAsync();

        FormClosed += (_, _) => updateCheckCancellation.Cancel();

        Controls.AddRange(new Control[]
        {
            widthLabel,
            widthInput,
            heightLabel,
            heightInput,
            languageLabel,
            languageInput,
            appNameLabel,
            versionLabel,
            versionValueLabel,
            checkUpdateButton,
            closeButton
        });

        ApplyLanguage(AppLanguage.GetText(Settings.Language));

        AcceptButton = closeButton;
        CancelButton = closeButton;
        initialized = true;
    }

    private void ApplyAndSave()
    {
        if (!initialized)
            return;

        Settings.Width = (int)widthInput.Value;
        Settings.Height = (int)heightInput.Value;
        Settings.Language = SelectedLanguage;
        applyAndSave(Settings);
    }

    private string SelectedLanguage =>
        AppLanguage.NormalizeCode(languageInput.SelectedValue as string);

    private void ApplyLanguage(AppLanguageText text)
    {
        Text = text.SettingsTitle;
        widthLabel.Text = text.WidthLabel;
        heightLabel.Text = text.HeightLabel;
        languageLabel.Text = text.LanguageLabel;
        versionLabel.Text = text.VersionLabel;
        if (checkUpdateButton.Enabled)
            checkUpdateButton.Text = text.CheckUpdateButton;
        closeButton.Text = text.CloseButton;
    }

    private async System.Threading.Tasks.Task CheckForUpdatesAsync()
    {
        var text = AppLanguage.GetText(SelectedLanguage);
        checkUpdateButton.Enabled = false;
        checkUpdateButton.Text = text.CheckingButton;
        try
        {
            var result = await UpdateChecker.CheckAsync(updateCheckCancellation.Token);
            if (IsDisposed)
                return;

            text = AppLanguage.GetText(SelectedLanguage);
            switch (result.Status)
            {
                case UpdateCheckStatus.UpdateAvailable:
                    var answer = MessageBox.Show(
                        this,
                        string.Format(text.UpdateAvailableMessage, result.LatestVersion, UpdateChecker.CurrentVersionText),
                        Text,
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);
                    if (answer == DialogResult.Yes)
                        OpenDownloadPage(result.DownloadUrl);
                    break;
                case UpdateCheckStatus.UpToDate:
                    MessageBox.Show(
                        this,
                        string.Format(text.UpToDateMessage, UpdateChecker.CurrentVersionText),
                        Text,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    break;
                default:
                    MessageBox.Show(
                        this,
                        text.UpdateCheckFailedMessage,
                        Text,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    break;
            }
        }
        catch (OperationCanceledException)
        {
            // フォームを閉じた場合は何も表示しない
        }
        finally
        {
            if (!IsDisposed)
            {
                checkUpdateButton.Enabled = true;
                checkUpdateButton.Text = AppLanguage.GetText(SelectedLanguage).CheckUpdateButton;
            }
        }
    }

    private static void OpenDownloadPage(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // ブラウザを開けない場合は何もしない（Release ページは README から辿れる）
        }
    }
}
