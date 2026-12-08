using System.Windows;

namespace lostnfound
{
    public partial class MainWindow : Window
    {
        private GenericStack<Item> undoStack = new GenericStack<Item>();
        private GenericQueue<Item> reviewQueue = new GenericQueue<Item>();




        public MainWindow()
        {
            InitializeComponent();
        }

        void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow w = new AddItemWindow();
            w.Owner = this;
            w.ShowDialog();
        }
        void btnEnqueue_Click(object sender, RoutedEventArgs e)
        {
            Item newItem = new Item(
                1,
                "Lost item description",
                "Sample Item",
                "Campus Building",
                "Lost",
                "General",
                "Black"
            );

            reviewQueue.Enqueue(newItem);
            MessageBox.Show("Added to queue. Current count: " + reviewQueue.Count);
        }
        void btnDequeue_Click(object sender, RoutedEventArgs e)
        {
            if (reviewQueue.IsEmpty())
            {
                MessageBox.Show("The queue is empty.");
                return;
            }

            Item nextItem = reviewQueue.Dequeue()!;
            undoStack.Push(nextItem);
            MessageBox.Show("Removed from queue. Remaining count: " + reviewQueue.Count);
        }

        void btnUndo_Click(object sender, RoutedEventArgs e)
        {
            if (undoStack.IsEmpty())
            {
                MessageBox.Show("Nothing to undo.");
                return;
            }

            Item lastItem = undoStack.Pop()!;
            reviewQueue.Enqueue(lastItem);
            MessageBox.Show("Undone. Current queue count: " + reviewQueue.Count);
        }
    }


}
