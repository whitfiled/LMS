/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Application.Workflows;

public interface ITrustedCurrentUser
{
    long? UserId { get; }
}
