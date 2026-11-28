namespace ElearningMvc.ViewModels.Shared;

public sealed record SaveBarVM(
    string CancelUrl,
    string SubmitText = "Yadda saxla",
    string CancelText = "Ləğv et");
