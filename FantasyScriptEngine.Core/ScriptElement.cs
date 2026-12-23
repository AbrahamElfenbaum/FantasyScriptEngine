using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Provides the base implementation for script elements that can be locked or unlocked.
    /// </summary>
    public abstract class ScriptElement
    {
        public bool IsLocked { get; private set; }

        public void Lock() => IsLocked = true;

        public void Unlock() => IsLocked = false;

        public abstract bool IsEmpty();
    }
}
