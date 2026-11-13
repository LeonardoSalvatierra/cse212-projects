using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue A with priority 9, then B with priority 1.
    // Expected Result: B is added after A.
    // Defect(s) Found: Passed. B was added to the back of the queue.
    public void TestPriorityQueue_1()
    {
        var queue = new PriorityQueue();
        queue.Enqueue("A", 9);
        queue.Enqueue("B", 1);

        Assert.AreEqual("[A (Pri:9), B (Pri:1)]", queue.ToString());
    }

    [TestMethod]
    // Scenario: The last item has the highest priority.
    // Expected Result: Dequeue returns B.
    // Defect(s) Found: Failed. Expected B, but got A. The search skipped the last item.
    public void TestPriorityQueue_2()
    {
        var queue = new PriorityQueue();
        queue.Enqueue("A", 1);
        queue.Enqueue("B", 9);

        Assert.AreEqual("B", queue.Dequeue());
    }

    [TestMethod]
    // Scenario: A and B tie for the highest priority.
    // Expected Result: Dequeue returns A because it arrived first.
    // Defect(s) Found: Failed. Expected A, but got B. The later item was selected on a tie.
    public void TestDequeueUsesFifoForTies()
    {
        var queue = new PriorityQueue();
        queue.Enqueue("A", 9);
        queue.Enqueue("B", 9);
        queue.Enqueue("C", 1);

        Assert.AreEqual("A", queue.Dequeue());
    }

    [TestMethod]
    // Scenario: Dequeue the only item in the queue.
    // Expected Result: Dequeue returns A and leaves the queue empty.
    // Defect(s) Found: Failed. Dequeue returned A, but A remained in the queue.
    public void TestDequeueRemovesItem()
    {
        var queue = new PriorityQueue();
        queue.Enqueue("A", 9);

        Assert.AreEqual("A", queue.Dequeue());
        Assert.AreEqual("[]", queue.ToString());
    }

    [TestMethod]
    // Scenario: Dequeue from an empty queue.
    // Expected Result: InvalidOperationException with the message "The queue is empty."
    // Defect(s) Found: Passed. Dequeue threw InvalidOperationException with the expected message.
    public void TestDequeueEmpty()
    {
        var queue = new PriorityQueue();

        var error = Assert.ThrowsException<InvalidOperationException>(
            () => queue.Dequeue());

        Assert.AreEqual("The queue is empty.", error.Message);
    }

    // Add more test cases as needed below.
}