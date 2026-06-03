Iterating over elements List in UI_StoryBook.DoWindowContents using foreach caused unnecessary GC allocations every frame, which were fixed by switching to a standard for loop.
