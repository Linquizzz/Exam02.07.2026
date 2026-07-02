using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Exam
{
    class BookControl
    {
        public List<Book> Books; 
        public void SaveBook(string[] book)
        {
            string filepath = "book.txt";
            using (StreamWriter sw = new StreamWriter(filepath))
            {
                for(int i = 0; i < book.Length; i++)
                {
                    sw.WriteLine(book[i]);
                }
            }
        }

        public void Sort(List<Book> books)
        {
            for (int i = 0; i < books.Count - 1; i++)
            {
                for(int j = 0; j < books.Count - 1 - i; j++)
                {
                    if (string.Compare(books[j].janr, books[j + 1].janr) > 0 && 
                        string.Compare(books[j].author, books[j + 1].author) > 0 &&
                        string.Compare(books[j].name, books[j + 1].name) > 0)
                    {
                        var temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }
    }
}
