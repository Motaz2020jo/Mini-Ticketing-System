using System;
using System.Collections.Generic;
using System.Text;

namespace TicketingSystem.Application.Common
{
    public class PageResult<T>
    {
        public List<T> Items {  get; set; }= new List<T>();
        public int TotalCount {  get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalCount;
    }
}
