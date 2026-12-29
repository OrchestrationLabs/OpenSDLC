namespace OpenSDLC.Modules.Execution.Contracts.Messages;

/// <summary>Why a message was not stored.</summary>
public enum SendMessageRefusal
{
    /// <summary>The text is missing, holds a NUL or is too long.</summary>
    TextNotAllowed,

    /// <summary>The run or its stage is not known.</summary>
    UnknownStage,

    /// <summary>The run has moved on from this stage.</summary>
    StageLeft,

    /// <summary>The question is already answered, or the stage never asked it.</summary>
    QuestionNotOpen,

    /// <summary>Another message has this id.</summary>
    IdAlreadyUsed,

    /// <summary>The stage holds as many messages as it can.</summary>
    TooManyMessages,
}
