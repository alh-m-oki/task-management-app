using System.ComponentModel.DataAnnotations;

namespace TaskManagementApp.Models
{
    /// <summary>
    /// タスク情報のクラス定義
    /// </summary>
    public class ToDoTask
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        //public TaskStatus Status { get; set; }
        [DataType(DataType.Date)] public DateTime ExpirationDate { get; set; }
        [DataType(DataType.Date)] public DateTime CreationDate { get; set; }
    }

    //public enum TaskStatus
    //{
    //    未着手,
    //    進行中,
    //    完了
    //}
}
