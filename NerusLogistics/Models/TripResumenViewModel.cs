namespace NerusLogistics.Models
{

    public class TripResumenViewModel {
        public Guid Id {get;set;}

        public TripResumenViewModel(){
            Id = Guid.NewGuid();
        }
    }
    
}