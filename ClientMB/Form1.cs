namespace ClientMB
{
    public partial class Form1 : Form
    {
        private IChatClient chatClient;
        
        private ClientContext context = new ClientContext()
        {
            Client = null, // You need to initialize this with your Orleans client instance
            CurrentChannel = "General",
            UserName = "User"
        };

        public Form1(IChatClient chatClient)
        {
            InitializeComponent();
            this.chatClient = chatClient;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Label clicked");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Button clicked");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Text changed");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //chatClient.Connect().GetAwaiter().GetResult();
            //await chatClient.JoinChannel(this.context, "canal1");
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Label clicked");
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMessage.Text))
            {
                ChatRoom.ChatMsg msg = new ChatRoom.ChatMsg("User", txtMessage.Text);
                lstBoxInformation.Items.Add($"[{msg.Created.LocalDateTime}] {msg.Author}:");
                lstBoxInformation.Items.Add("--------------------------------------------------");
                lstBoxInformation.SelectedIndex = lstBoxInformation.Items.Count - 1; // Auto-scroll to the latest message
                lstBoxInformation.Refresh();
                txtMessage.Clear();

                //ChatRoom.ClientContext context = new ChatRoom.ClientContext
                //{
                //    Client = null, // You need to initialize this with your Orleans client instance
                //    CurrentChannel = "General",
                //    IsConnectedToChannel = true,
                //    UserName = "User"
                //};

                //if (context.IsConnectedToChannel && context.CurrentChannel is not null)
                //{
                //    var room = context.Client.GetGrain<ChatRoom.IChannelGrain>(context.CurrentChannel);
                //    room.Message(msg);
                //}
                //else
                //{
                //    lblLogger.Text = "You are not connected to any channel!";
                //}
            }
            else
            {
                lblLogger.Text = "Message cannot be empty!";
            }
        }

        private void btnChannelOne_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void btnChannel2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void aaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Menu item clicked");


        }
    }
}
