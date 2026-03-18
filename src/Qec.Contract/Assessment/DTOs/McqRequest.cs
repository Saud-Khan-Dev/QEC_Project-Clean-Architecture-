namespace Qec.Contract.Assessment.DTOs;

public record McqRequest(

    string Text,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string CorrectOption
);