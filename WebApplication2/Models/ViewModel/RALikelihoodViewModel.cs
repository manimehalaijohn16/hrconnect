using System;

namespace Eng360Web.Models.ViewModel
{
    public class RALikelihoodViewModel
    {
        public int RMLHID { get; set; }
        public Nullable<int> Likelihood_Value { get; set; }
        public string Likelihood_Type { get; set; }
        public string Likelihood_Description { get; set; }

    }
}