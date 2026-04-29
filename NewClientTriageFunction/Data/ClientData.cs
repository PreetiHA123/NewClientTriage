using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewClientTriageFunction.Data;

[Table("client_data_v2")]
public class ClientData
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string? ClientFirstName { get; set; }
    public string? ClientLastName { get; set; }
    public string? ClientFunding { get; set; }
    public int ClientAge { get; set; }
    public string? Q1 { get; set; }
    public string? Q2 { get; set; }
    public string? Q3 { get; set; }
    public string? Q4 { get; set; }
    public string? Q5 { get; set; }
    public int TotalScore { get; set; }
    public string? ClientSource { get; set; }
    public string? TriageAnswer { get; set; }
    public string? Prediction { get; set; }
    public string? ClientReason { get; set; }
    public string? ClientTell { get; set; }
    public string? ClientHa { get; set; }
    public string? ClientIp { get; set; }
    public string? Clinic { get; set; }
}
