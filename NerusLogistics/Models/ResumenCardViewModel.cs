namespace NerusLogistics.Models
{
    public class ResumenCardViewModel {
        public string Title {get;set;}
        public string Value {get;set;}

        public ResumenCardViewModel(string title, string val){
            this.Title = title;
            this.Value = val;
        }
    }
    
}