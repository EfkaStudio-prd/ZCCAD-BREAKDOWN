using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

namespace MatterLib;

public static class SplitCommandLine
{
	[CompilerGenerated]
	private sealed class ᜀ
	{
		public bool ᜀ;

		internal bool ᜁ(char A_0)
		{
			bool result = default;
			while (true)
			{
				bool flag = A_0 == '"';
				int num = 1;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 1:
						if (flag)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto case 7;
					case 6:
						num2 = 0;
						goto IL_0081;
					case 0:
						num = 2;
						continue;
					case 2:
						num2 = ((A_0 == ' ') ? 1 : 0);
						goto IL_0081;
					case 4:
						ᜀ = !ᜀ;
						num = 7;
						continue;
					case 7:
						num = 3;
						continue;
					case 3:
						num = (ᜀ ? 6 : 0);
						continue;
					case 5:
						{
							return result;
						}
						IL_0081:
						result = (byte)num2 != 0;
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class ᜁ : IEnumerable<string>, IEnumerator<string>
	{
		private int m_ᜀ;

		private string m_ᜁ;

		private int m_ᜂ;

		private string m_ᜃ;

		public string ᜄ;

		private Func<char, bool> m_ᜅ;

		public Func<char, bool> ᜆ;

		private int m_ᜇ;

		private int m_ᜈ;

		[DebuggerHidden]
		public ᜁ(int A_0)
		{
			this.m_ᜀ = A_0;
			this.m_ᜂ = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		private void ᜁ()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜁ
			this.ᜁ();
		}

		private bool ᜈ()
		{
			switch (0)
			{
			}
			bool flag2 = default;
			bool flag = default;
			while (true)
			{
				int num = this.m_ᜀ;
				int num2 = 9;
				while (true)
				{
					switch (num2)
					{
					case 9:
						num2 = num switch
						{
							1 => 8, 
							0 => 0, 
							2 => 3, 
							_ => 12, 
						};
						continue;
					case 8:
						this.m_ᜀ = -1;
						this.m_ᜇ = this.m_ᜈ + 1;
						num2 = 10;
						continue;
					case 10:
						if (1 == 0)
						{
						}
						goto IL_0199;
					case 6:
						if (flag2)
						{
							num2 = 4;
							continue;
						}
						goto IL_0199;
					case 2:
					case 7:
						flag = this.m_ᜈ < this.m_ᜃ.Length;
						num2 = 5;
						continue;
					case 5:
						if (flag)
						{
							flag2 = this.m_ᜅ(this.m_ᜃ[this.m_ᜈ]);
							num2 = 6;
						}
						else
						{
							num2 = 11;
						}
						continue;
					case 4:
						this.m_ᜁ = this.m_ᜃ.Substring(this.m_ᜇ, this.m_ᜈ - this.m_ᜇ);
						this.m_ᜀ = 1;
						return true;
					case 11:
						this.m_ᜁ = this.m_ᜃ.Substring(this.m_ᜇ);
						this.m_ᜀ = 2;
						return true;
					case 1:
						return false;
					case 12:
						num2 = 1;
						continue;
					case 0:
						this.m_ᜀ = -1;
						this.m_ᜇ = 0;
						this.m_ᜈ = 0;
						num2 = 2;
						continue;
					case 3:
						{
							this.m_ᜀ = -1;
							return false;
						}
						IL_0199:
						this.m_ᜈ++;
						num2 = 7;
						continue;
					}
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜈ
			return this.ᜈ();
		}

		[SpecialName]
		[DebuggerHidden]
		private string ᜅ()
		{
			return this.m_ᜁ;
		}

		string IEnumerator<string>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜅ
			return this.ᜅ();
		}

		[DebuggerHidden]
		private void ᜂ()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜂ
			this.ᜂ();
		}

		[SpecialName]
		[DebuggerHidden]
		private object ᜇ()
		{
			return this.m_ᜁ;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜇ
			return this.ᜇ();
		}

		[DebuggerHidden]
		private IEnumerator<string> ᜃ()
		{
			int num = 5;
			ᜁ ᜁ2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (this.m_ᜀ == -2)
					{
						if (true)
						{
						}
						num = 3;
						break;
					}
					goto IL_0044;
				case 1:
					this.m_ᜀ = 0;
					ᜁ2 = this;
					num = 2;
					break;
				case 3:
					num = 4;
					break;
				case 4:
					if (this.m_ᜂ == Environment.CurrentManagedThreadId)
					{
						num = 1;
						break;
					}
					goto IL_0044;
				case 0:
				case 2:
					{
						ᜁ2.m_ᜃ = ᜄ;
						ᜁ2.m_ᜅ = ᜆ;
						return ᜁ2;
					}
					IL_0044:
					ᜁ2 = new ᜁ(0);
					num = 0;
					break;
				}
			}
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜃ
			return this.ᜃ();
		}

		[DebuggerHidden]
		private IEnumerator ᜀ()
		{
			return ᜃ();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜀ
			return this.ᜀ();
		}
	}

	public static IEnumerable<string> DoSplit(string commandLine)
	{
		bool ᜀ2 = false;
		IEnumerable<string> result = from A_0 in commandLine.Split((char A_0) =>
			{
				bool result2 = default;
				while (true)
				{
					bool flag = A_0 == '"';
					int num = 1;
					while (true)
					{
						int num2;
						switch (num)
						{
						case 1:
							if (flag)
							{
								if (true)
								{
								}
								num = 4;
								continue;
							}
							goto case 7;
						case 6:
							num2 = 0;
							goto IL_0081;
						case 0:
							num = 2;
							continue;
						case 2:
							num2 = ((A_0 == ' ') ? 1 : 0);
							goto IL_0081;
						case 4:
							ᜀ2 = !ᜀ2;
							num = 7;
							continue;
						case 7:
							num = 3;
							continue;
						case 3:
							num = (ᜀ2 ? 6 : 0);
							continue;
						case 5:
							{
								return result2;
							}
							IL_0081:
							result2 = (byte)num2 != 0;
							num = 5;
							continue;
						}
						break;
					}
				}
			})
			select A_0.Trim().TrimMatchingQuotes('"') into A_0
			where !string.IsNullOrEmpty(A_0)
			select A_0;
		if (true)
		{
		}
		return result;
	}

	[IteratorStateMachine(typeof(ᜁ))]
	public static IEnumerable<string> Split(this string str, Func<char, bool> controller)
	{
		return new ᜁ(-2)
		{
			ᜄ = str,
			ᜆ = controller
		};
	}

	public static string TrimMatchingQuotes(this string input, char quote)
	{
		string result = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (input.Length >= 2)
					{
						num = 9;
						continue;
					}
					goto IL_006f;
				case 3:
					result = input.Substring(1, input.Length - 2);
					if (true)
					{
					}
					num = 6;
					continue;
				case 5:
					num2 = 0;
					goto IL_00c6;
				case 9:
					num = 4;
					continue;
				case 4:
					if (input[0] == quote)
					{
						num = 7;
						continue;
					}
					goto IL_006f;
				case 7:
					num = 8;
					continue;
				case 8:
					num2 = ((input[input.Length - 1] == quote) ? 1 : 0);
					goto IL_00c6;
				case 1:
					if (!flag)
					{
						result = input;
						num = 2;
					}
					else
					{
						num = 3;
					}
					continue;
				case 2:
				case 6:
					{
						return result;
					}
					IL_006f:
					num = 5;
					continue;
					IL_00c6:
					flag = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}
}
