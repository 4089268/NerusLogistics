namespace NerusLogistics.Models
{
    public class ResumenCardViewModel {
        public string Title {get;set;}
        public int Value {get;set;}

        public ResumenCardViewModel(string title, int val){
            this.Title = title;
            this.Value = val;
        }
    }
    
}