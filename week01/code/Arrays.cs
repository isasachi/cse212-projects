public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // TODO Problem 1 Start
        // Remember: Using comments in your program, write down your process for solving this problem
        // step by step before you write the code. The plan should be clear enough that it could
        // be implemented by another person.

        //PLAN OF IMPLEMENTATION
        // I will start by defining the inputs clearly: the first number will be the base and the second will be how many multiples I need. 
        // I will decide to use an array to hold the results, then I will set up a loop that runs from 1 to the number of multiples, 
        // multiplying the base by the loop index each time. I will store each result in the array as I go, and once the loop finishes, 
        // I will return the array and test it with sample inputs to confirm it works as expected.

        double[] multiples = new double[length];

        for (int i = 0; i < length; i++)
        {
            multiples[i] = number * (i + 1);
        }

        return multiples; // replace this return statement with your own
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // TODO Problem 2 Start
        // Remember: Using comments in your program, write down your process for solving this problem
        // step by step before you write the code. The plan should be clear enough that it could
        // be implemented by another person.

        // Step 1: Understand the problem
        // We need to move the last 'amount' elements of the list to the front,
        // and shift the remaining elements to the right.

         // Step 2: Handle cases where amount might be equal to the size of the list
        // In that case, the list remains the same. We can also handle modulo to ensure safe rotations.
        amount = amount % data.Count; // ensures rotation stays within bounds

        // Step 3: Use GetRange to slice the list
        // - Get the last 'amount' elements
        List<int> rightSlice = data.GetRange(data.Count - amount, amount);

        // - Get the first part of the list (everything before the last 'amount' elements)
        List<int> leftSlice = data.GetRange(0, data.Count - amount);

        // Step 4: Clear the original list to prepare for new ordering
        data.Clear();

        // Step 5: Add the last 'amount' elements first
        data.AddRange(rightSlice);

        // Step 6: Add the remaining elements after
        data.AddRange(leftSlice);

    }
}
