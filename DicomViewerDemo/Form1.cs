using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.IO;

namespace DicomViewerDemo
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		private string _currentFile = "";
		private int _currentIndex;
		private System.Windows.Forms.MainMenu mainMenu1;
		private System.Windows.Forms.MenuItem menuFile;
		private System.Windows.Forms.MenuItem menuFileOpen;
		private System.Windows.Forms.MenuItem menuItem3;
		private System.Windows.Forms.MenuItem menuExit;
		private System.Windows.Forms.MenuItem menuHelp;
		private System.Windows.Forms.MenuItem menuAbout;
		private Atalasoft.Imaging.WinControls.WorkspaceViewer workspaceViewer1;
		private Atalasoft.Imaging.WinControls.ThumbnailView thumbnailView1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.TreeView tvMetadata;
		private System.Windows.Forms.MenuItem menuTool;
		private System.Windows.Forms.MenuItem menuToolMagnifier;
		private System.Windows.Forms.MenuItem menuToolZoom;
		private System.Windows.Forms.MenuItem menuToolPan;
		private System.Windows.Forms.MenuItem menuToolNone;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			// Register the DICOM decoder.
			try
			{
				Atalasoft.Imaging.Codec.RegisteredDecoders.Decoders.Insert(0, new Atalasoft.Imaging.Codec.Dicom.DicomDecoder());
			}
			catch (Atalasoft.Imaging.AtalasoftLicenseException)
			{
				this.menuFile.Enabled = false;
				ShowLicenseMessage("DICOM Add-on");
			}
		}

		private void ShowLicenseMessage(string product)
		{
			if (MessageBox.Show("This demo requires a " + product + " license.\r\nAn evaluation license can be requested with our activation utility.\r\n\r\nWould you like to run this utility now?", product + " License Required", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
			{
				string activationUtil = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ProgramFiles) + "\\Atalasoft\\DotImage ";

				// Use reflection to find out which version of DotImage we are using.
				System.Reflection.AssemblyName[] assemblies = System.Reflection.Assembly.GetExecutingAssembly().GetReferencedAssemblies();
				foreach (System.Reflection.AssemblyName name in assemblies)
				{
					if (name.Name == "Atalasoft.dotImage")
					{
						activationUtil += name.Version.ToString(2);
						break;
					}
				}

				activationUtil += "\\AtalasoftToolkitActivation.exe";

				if (System.IO.File.Exists(activationUtil))
					System.Diagnostics.Process.Start(activationUtil);
				else
					MessageBox.Show("We were unable to location the activation utility on this system.\r\nPlease run it from the start menu.", "AtalasoftToolkitActivation.exe Not Found");
			}
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(Form1));
			this.mainMenu1 = new System.Windows.Forms.MainMenu();
			this.menuFile = new System.Windows.Forms.MenuItem();
			this.menuFileOpen = new System.Windows.Forms.MenuItem();
			this.menuItem3 = new System.Windows.Forms.MenuItem();
			this.menuExit = new System.Windows.Forms.MenuItem();
			this.menuTool = new System.Windows.Forms.MenuItem();
			this.menuToolMagnifier = new System.Windows.Forms.MenuItem();
			this.menuToolPan = new System.Windows.Forms.MenuItem();
			this.menuToolZoom = new System.Windows.Forms.MenuItem();
			this.menuHelp = new System.Windows.Forms.MenuItem();
			this.menuAbout = new System.Windows.Forms.MenuItem();
			this.workspaceViewer1 = new Atalasoft.Imaging.WinControls.WorkspaceViewer();
			this.thumbnailView1 = new Atalasoft.Imaging.WinControls.ThumbnailView();
			this.panel1 = new System.Windows.Forms.Panel();
			this.tvMetadata = new System.Windows.Forms.TreeView();
			this.menuToolNone = new System.Windows.Forms.MenuItem();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// mainMenu1
			// 
			this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					  this.menuFile,
																					  this.menuTool,
																					  this.menuHelp});
			// 
			// menuFile
			// 
			this.menuFile.Index = 0;
			this.menuFile.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					 this.menuFileOpen,
																					 this.menuItem3,
																					 this.menuExit});
			this.menuFile.Text = "&File";
			// 
			// menuFileOpen
			// 
			this.menuFileOpen.Index = 0;
			this.menuFileOpen.Shortcut = System.Windows.Forms.Shortcut.CtrlO;
			this.menuFileOpen.Text = "&Open";
			this.menuFileOpen.Click += new System.EventHandler(this.menuFileOpen_Click);
			// 
			// menuItem3
			// 
			this.menuItem3.Index = 1;
			this.menuItem3.Text = "-";
			// 
			// menuExit
			// 
			this.menuExit.Index = 2;
			this.menuExit.Text = "E&xit";
			this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
			// 
			// menuTool
			// 
			this.menuTool.Index = 1;
			this.menuTool.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					 this.menuToolNone,
																					 this.menuToolMagnifier,
																					 this.menuToolPan,
																					 this.menuToolZoom});
			this.menuTool.Text = "&Tool";
			// 
			// menuToolMagnifier
			// 
			this.menuToolMagnifier.Index = 1;
			this.menuToolMagnifier.RadioCheck = true;
			this.menuToolMagnifier.Text = "&Magnifier";
			this.menuToolMagnifier.Click += new System.EventHandler(this.menuToolMagnifier_Click);
			// 
			// menuToolPan
			// 
			this.menuToolPan.Index = 2;
			this.menuToolPan.RadioCheck = true;
			this.menuToolPan.Text = "&Pan";
			this.menuToolPan.Click += new System.EventHandler(this.menuToolPan_Click);
			// 
			// menuToolZoom
			// 
			this.menuToolZoom.Index = 3;
			this.menuToolZoom.RadioCheck = true;
			this.menuToolZoom.Text = "&Zoom";
			this.menuToolZoom.Click += new System.EventHandler(this.menuToolZoom_Click);
			// 
			// menuHelp
			// 
			this.menuHelp.Index = 2;
			this.menuHelp.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
																					 this.menuAbout});
			this.menuHelp.Text = "&Help";
			// 
			// menuAbout
			// 
			this.menuAbout.Index = 0;
			this.menuAbout.Text = "&About...";
			this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
			// 
			// workspaceViewer1
			// 
			this.workspaceViewer1.AntialiasDisplay = Atalasoft.Imaging.WinControls.AntialiasDisplayMode.ScaleToGray;
			this.workspaceViewer1.BackColor = System.Drawing.SystemColors.Window;
			this.workspaceViewer1.Centered = true;
			this.workspaceViewer1.DisplayProfile = null;
			this.workspaceViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.workspaceViewer1.Location = new System.Drawing.Point(0, 0);
			this.workspaceViewer1.Magnifier.BackColor = System.Drawing.Color.White;
			this.workspaceViewer1.Magnifier.BorderColor = System.Drawing.Color.Black;
			this.workspaceViewer1.Magnifier.Size = new System.Drawing.Size(100, 100);
			this.workspaceViewer1.Name = "workspaceViewer1";
			this.workspaceViewer1.OutputProfile = null;
			this.workspaceViewer1.Selection = null;
			this.workspaceViewer1.Size = new System.Drawing.Size(536, 449);
			this.workspaceViewer1.TabIndex = 0;
			this.workspaceViewer1.Text = "workspaceViewer1";
			// 
			// thumbnailView1
			// 
			this.thumbnailView1.AutoDragDrop = false;
			this.thumbnailView1.BackColor = System.Drawing.SystemColors.Window;
			this.thumbnailView1.CaptionLines = 0;
			this.thumbnailView1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.thumbnailView1.DragDistanceTrigger = 20;
			this.thumbnailView1.DragSelectionColor = System.Drawing.Color.Red;
			this.thumbnailView1.ForeColor = System.Drawing.SystemColors.WindowText;
			this.thumbnailView1.HighlightBackgroundColor = System.Drawing.SystemColors.Highlight;
			this.thumbnailView1.HighlightTextColor = System.Drawing.SystemColors.HighlightText;
			this.thumbnailView1.LoadErrorMessage = "";
			this.thumbnailView1.LoadMethod = Atalasoft.Imaging.WinControls.ThumbLoadMethod.EntireFolder;
			this.thumbnailView1.Location = new System.Drawing.Point(0, 449);
			this.thumbnailView1.Margins = new Atalasoft.Imaging.WinControls.Margin(4, 4, 4, 4);
			this.thumbnailView1.MaxWorkerThreads = 3;
			this.thumbnailView1.Name = "thumbnailView1";
			this.thumbnailView1.SelectedItemStyle = Atalasoft.Imaging.WinControls.SelectedItemRenderStyle.Extended;
			this.thumbnailView1.SelectionRectangleBackColor = System.Drawing.Color.Transparent;
			this.thumbnailView1.SelectionRectangleDashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
			this.thumbnailView1.SelectionRectangleLineColor = System.Drawing.Color.Black;
			this.thumbnailView1.Size = new System.Drawing.Size(816, 128);
			this.thumbnailView1.TabIndex = 1;
			this.thumbnailView1.Text = "thumbnailView1";
			this.thumbnailView1.ThumbnailBackground = null;
			this.thumbnailView1.ThumbnailLayout = Atalasoft.Imaging.WinControls.ThumbnailLayout.Horizontal;
			this.thumbnailView1.ThumbnailOffset = new System.Drawing.Point(0, 0);
			this.thumbnailView1.ThumbnailSize = new System.Drawing.Size(100, 100);
			this.thumbnailView1.SelectedIndexChanged += new System.EventHandler(this.thumbnailView1_SelectedIndexChanged);
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.tvMetadata);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new System.Drawing.Point(536, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(280, 449);
			this.panel1.TabIndex = 2;
			// 
			// tvMetadata
			// 
			this.tvMetadata.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.tvMetadata.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tvMetadata.ImageIndex = -1;
			this.tvMetadata.Location = new System.Drawing.Point(0, 0);
			this.tvMetadata.Name = "tvMetadata";
			this.tvMetadata.SelectedImageIndex = -1;
			this.tvMetadata.Size = new System.Drawing.Size(280, 449);
			this.tvMetadata.TabIndex = 0;
			// 
			// menuToolNone
			// 
			this.menuToolNone.Checked = true;
			this.menuToolNone.Index = 0;
			this.menuToolNone.RadioCheck = true;
			this.menuToolNone.Text = "None";
			this.menuToolNone.Click += new System.EventHandler(this.menuToolNone_Click);
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(816, 577);
			this.Controls.Add(this.workspaceViewer1);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.thumbnailView1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Menu = this.mainMenu1;
			this.MinimumSize = new System.Drawing.Size(600, 488);
			this.Name = "Form1";
			this.Text = "Atalasoft DICOM Viewer";
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		#region File Menu

		private void menuFileOpen_Click(object sender, System.EventArgs e)
		{
			using (OpenFileDialog dlg = new OpenFileDialog())
			{
				dlg.Filter = "All Files (*.*)|*.*";
				if (dlg.ShowDialog(this) == DialogResult.OK) 
				{
					using (FileStream fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
                        using (Atalasoft.Imaging.Codec.Dicom.DicomDecoder decoder = new Atalasoft.Imaging.Codec.Dicom.DicomDecoder())
                        {

                            // This demo only cares about DICOM images.
                            if (!decoder.IsValidFormat(fs))
                            {
                                MessageBox.Show(this, "The image selected is not a recognized DICOM format.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            // Reset controls.
                            this._currentFile = dlg.FileName;
                            this._currentIndex = 0;
                            this.workspaceViewer1.Images.Clear();
                            this.thumbnailView1.Items.Clear();
                            this.tvMetadata.Nodes.Clear();

                            fs.Seek(0, SeekOrigin.Begin);
                            LoadMetadata(fs);

                            // Only keep one image in memory at a time.
                            fs.Seek(0, SeekOrigin.Begin);
                            this.workspaceViewer1.Open(fs, 0);

                            // Add the thumbnails.
                            fs.Seek(0, SeekOrigin.Begin);
                            int count = decoder.GetFrameCount(fs);
                            Atalasoft.Imaging.WinControls.Thumbnail[] thumbs = new Atalasoft.Imaging.WinControls.Thumbnail[count];
                            for (int i = 0; i < count; i++)
                            {
                                thumbs[i] = new Atalasoft.Imaging.WinControls.Thumbnail(dlg.FileName, i, "", "");
                            }
                            this.thumbnailView1.Items.AddRange(thumbs);
                        }
					}
				}
			}
		}

		private void menuExit_Click(object sender, System.EventArgs e)
		{
			this.Close();
		}

		#endregion

		#region Help Menu

		private void menuAbout_Click(object sender, System.EventArgs e)
		{
			AtalaDemos.AboutBox.About frm = new AtalaDemos.AboutBox.About("About...", "Atalasoft DICOM Viewer");
			frm.Description = "This demo loads DICOM images and metadata using the Atalasoft.dotImage.Dicom assembly.  \r\n\r\nFor a demo that shows Dicom Leveling, plese try the Dicom Leveling Demo.";
			frm.ShowDialog(this);
			frm.Dispose();
		}

		#endregion

		#region Tool Menu

		private void menuToolNone_Click(object sender, System.EventArgs e)
		{
			this.workspaceViewer1.MouseTool = Atalasoft.Imaging.WinControls.MouseToolType.None;

			this.menuToolNone.Checked = true;
			this.menuToolMagnifier.Checked = false;
			this.menuToolPan.Checked = false;
			this.menuToolZoom.Checked = false;
		}

		private void menuToolMagnifier_Click(object sender, System.EventArgs e)
		{
			this.workspaceViewer1.MouseTool = Atalasoft.Imaging.WinControls.MouseToolType.Magnifier;
			this.workspaceViewer1.Magnifier.Zoom = this.workspaceViewer1.Zoom * 4;

			this.menuToolNone.Checked = false;
			this.menuToolMagnifier.Checked = true;
			this.menuToolPan.Checked = false;
			this.menuToolZoom.Checked = false;
		}

		private void menuToolPan_Click(object sender, System.EventArgs e)
		{
			this.workspaceViewer1.MouseTool = Atalasoft.Imaging.WinControls.MouseToolType.Pan;

			this.menuToolNone.Checked = false;
			this.menuToolMagnifier.Checked = false;
			this.menuToolPan.Checked = true;
			this.menuToolZoom.Checked = false;
		}

		private void menuToolZoom_Click(object sender, System.EventArgs e)
		{
			this.workspaceViewer1.MouseTool = Atalasoft.Imaging.WinControls.MouseToolType.Zoom;

			this.menuToolNone.Checked = false;
			this.menuToolMagnifier.Checked = false;
			this.menuToolPan.Checked = false;
			this.menuToolZoom.Checked = true;
		}

		#endregion

		#region Events

		private void thumbnailView1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			// Load the selected thumbnail.
			if (this.thumbnailView1.FocusedItem != null)
			{
				int index = this.thumbnailView1.SelectedIndices[0];
				if (index != this._currentIndex)
				{
					this._currentIndex = index;
					this.workspaceViewer1.Open(this._currentFile, index);
				}
			}
		}

		#endregion

		#region Metadata

		private void LoadMetadata(FileStream fs)
		{
			this.tvMetadata.Nodes.Clear();

			try
			{
                using (Atalasoft.Imaging.Codec.Dicom.DicomHeaderParser parser = new Atalasoft.Imaging.Codec.Dicom.DicomHeaderParser(fs))
                {

                    LookupTagData(parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup.Acquisition);
                    LookupTagData(parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup.Command);
                    LookupTagData(parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup.Identifying);
                    LookupTagData(parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup.ImagePresentation);
                    LookupTagData(parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup.Patient);
                    LookupTagData(parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup.Relationship);
                    LookupTagData(parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup.Text);
                }
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Metadata Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			if (this.tvMetadata.Nodes.Count > 0)
			{
				this.tvMetadata.ExpandAll();
				this.tvMetadata.SelectedNode = this.tvMetadata.Nodes[0];
			}
		}

		private void LookupTagData(Atalasoft.Imaging.Codec.Dicom.DicomHeaderParser parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup group)
		{
			TreeNode parentNode = new TreeNode(group.ToString());

			switch (group)
			{
				case Atalasoft.Imaging.Codec.Dicom.DicomGroup.Acquisition:
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.GroupComments, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionContrastBolusAgent, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionEchoTime, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionGantryTilt, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionInversionTime, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionKVP, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionRadionuclide, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionRepetitionTime, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.AcquisitionSliceThickness, parentNode);
					break;
				case Atalasoft.Imaging.Codec.Dicom.DicomGroup.Command:
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.GroupComments, parentNode);
					break;
				case Atalasoft.Imaging.Codec.Dicom.DicomGroup.Identifying:
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.GroupComments, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingAcquisitionDate, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingAcquisitionTime, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingCreationDate, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingCreationTime, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingImageDate, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingImageTime, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingImageType, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingModality, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingRecognitionCode, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingSeriesDate, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingSeriesTime, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingStudyDate, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.IdentifyingStudyTime, parentNode);
					break;
				case Atalasoft.Imaging.Codec.Dicom.DicomGroup.ImagePresentation:
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.GroupComments, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.ImagePresentationBitsAllocated, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.ImagePresentationBitsStored, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.ImagePresentationColumns, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.ImagePresentationHighBit, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.ImagePresentationNumberOfFrames, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.ImagePresentationPixelRepresentation, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.ImagePresentationPixelSize, parentNode);
					break;
				case Atalasoft.Imaging.Codec.Dicom.DicomGroup.Patient:
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.GroupComments, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.PatientAge, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.PatientBirthdate, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.PatientID, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.PatientName, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.PatientSex, parentNode);
					break;
				case Atalasoft.Imaging.Codec.Dicom.DicomGroup.Relationship:
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.GroupComments, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.RelationshipPositionReference, parentNode);
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.RelationshipSliceLocation, parentNode);
					break;
				case Atalasoft.Imaging.Codec.Dicom.DicomGroup.Text:
					LookupTagData(parser, group, Atalasoft.Imaging.Codec.Dicom.DicomTag.GroupComments, parentNode);
					break;
			}

			if (parentNode.Nodes.Count > 0) this.tvMetadata.Nodes.Add(parentNode);
		}

		private void LookupTagData(Atalasoft.Imaging.Codec.Dicom.DicomHeaderParser parser, Atalasoft.Imaging.Codec.Dicom.DicomGroup group, Atalasoft.Imaging.Codec.Dicom.DicomTag tag, TreeNode parentNode)
		{
			string s = parser.GetString(group, 0, tag, 0);
			if (s.Length > 0)
			{
				TreeNode node = new TreeNode(tag.ToString());
				node.Nodes.Add(s);

				for (uint i = 1; i < 100; i++)
				{
					s = parser.GetString(group, 0, tag, i);
					if (s.Length == 0) break;
					node.Nodes.Add(s);
				}

				parentNode.Nodes.Add(node);
			}
		}

		#endregion

	}
}
