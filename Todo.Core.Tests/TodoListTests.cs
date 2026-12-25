using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Todo.Core;
using System.Linq;
using System.IO;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }
        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }
        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy me a game");
            list.Add("Break a leg");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy me a game", found[0].Title);
        }

        [Fact]
        public void Save_CreatesJsonFile()
        {
            var list = new TodoList();
            list.Add("Buy me a game");
            list.Add("Break a leg");

            string path = "todos.json";

            list.Save(path);

            Assert.True(File.Exists(path));

            File.Delete(path);
        }

        [Fact]
        public void Load_RestoresTasksFromJson()
        {
            var originalList = new TodoList();
            originalList.Add("Buy me a game");
            originalList.Add("Break a leg");

            string path = "todos.json";

            originalList.Save(path);

            var loadedList = new TodoList();
            loadedList.Load(path);

            Assert.Equal(2, loadedList.Count);
            Assert.Equal("Buy me a game", loadedList.Items[0].Title);
            Assert.Equal("Break a leg", loadedList.Items[1].Title);

            File.Delete(path);
        }
    }
}
