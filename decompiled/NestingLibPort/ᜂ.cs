using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NestingLibPort.Algorithm;

[DefaultMember("Item")]
[DebuggerTypeProxy(typeof(global::ᜂ<>.ᜁ))]
[DebuggerDisplay("Count = {Count}, Capacity = {Capacity}")]
internal sealed class ᜂ<ᜀ> : IList<ᜀ>, IList
{
	[DebuggerNonUserCode]
	private sealed class ᜁ
	{
		private readonly global::ᜂ<ᜀ> ᜀ;

		public ᜁ(global::ᜂ<ᜀ> A_0)
		{
			this.ᜀ = A_0;
		}

		[SpecialName]
		public ᜀ[] ᜁ()
		{
			if (true)
			{
			}
			ᜀ[] array = new ᜀ[this.ᜀ.get_Count()];
			((ICollection<ᜀ>)this.ᜀ).CopyTo(array, 0);
			return array;
		}
	}

	[CompilerGenerated]
	private sealed class ᜀ : IEnumerator<ᜀ>
	{
		private int m_ᜀ;

		private ᜀ m_ᜁ;

		public global::ᜂ<ᜀ> ᜂ;

		private int m_ᜃ;

		private int m_ᜄ;

		[DebuggerHidden]
		public ᜀ(int A_0)
		{
			this.ᜀ = A_0;
		}

		[DebuggerHidden]
		private void ᜀ()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜀ
			this.ᜀ();
		}

		private bool ᜅ()
		{
			bool flag = default;
			while (true)
			{
				int num = this.ᜀ;
				int num2 = 8;
				while (true)
				{
					switch (num2)
					{
					case 8:
						num2 = ((num == 0) ? 10 : 5);
						continue;
					case 4:
						return false;
					case 2:
						if (true)
						{
						}
						num2 = 9;
						continue;
					case 9:
						num2 = ((num == 1) ? 6 : 0);
						continue;
					case 6:
					{
						this.ᜀ = -1;
						int num3 = this.ᜄ + 1;
						this.ᜄ = num3;
						num2 = 1;
						continue;
					}
					case 5:
						num2 = 2;
						continue;
					case 10:
						this.ᜀ = -1;
						this.ᜃ = ᜂ.get_Count();
						this.ᜄ = 0;
						num2 = 11;
						continue;
					case 1:
					case 11:
						flag = this.ᜄ != this.ᜃ;
						num2 = 3;
						continue;
					case 3:
						if (flag)
						{
							this.ᜁ = ᜂ.ᜄ(this.ᜄ);
							this.ᜀ = 1;
							return true;
						}
						num2 = 7;
						continue;
					case 0:
						num2 = 4;
						continue;
					case 7:
						return false;
					}
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜅ
			return this.ᜅ();
		}

		[SpecialName]
		[DebuggerHidden]
		private ᜀ ᜄ()
		{
			return this.ᜁ;
		}

		ᜀ IEnumerator<ᜀ>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜄ
			return this.ᜄ();
		}

		[DebuggerHidden]
		private void ᜁ()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜁ
			this.ᜁ();
		}

		[SpecialName]
		[DebuggerHidden]
		private object ᜃ()
		{
			return this.ᜁ;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜃ
			return this.ᜃ();
		}
	}

	private const int m_ᜀ = 8;

	private ᜀ[] m_ᜁ;

	private int m_ᜂ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int m_ᜃ;

	public ᜂ(int A_0)
	{
		int a_ = 5;
		base._002Ector();
		if (A_0 < 1)
		{
			throw new ArgumentOutOfRangeException(Individual.b("룚볜꿞胠胢賤鏦部", a_), Individual.b("飚볜꿞胠胢賤鏦部쯪胬髮苰蟲헴闶鳸\udbfa髼跾搀戂焄戆笈⬊礌朎瀐紒㔔✖㜘", a_));
		}
		this.ᜁ = new ᜀ[A_0];
	}

	public ᜂ(IEnumerable<ᜀ> A_0)
	{
		int num = A_0.Count();
		if (num <= 0)
		{
			this.ᜁ = new ᜀ[8];
			return;
		}
		this.ᜁ = new ᜀ[num];
		this.ᜀ(0, A_0, num);
	}

	public ᜂ()
		: this(8)
	{
	}

	[SpecialName]
	private bool ᜇ()
	{
		return false;
	}

	bool ICollection<ᜀ>.get_IsReadOnly()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜇ
		return this.ᜇ();
	}

	[SpecialName]
	public ᜀ get_Item(int index)
	{
		if (true)
		{
		}
		ᜂ(get_Count(), index);
		return ᜄ(index);
	}

	[SpecialName]
	public void set_Item(int index, ᜀ value)
	{
		if (true)
		{
		}
		ᜂ(get_Count(), index);
		ᜂ(index, value);
	}

	public void Insert(int index, ᜀ item)
	{
		if (true)
		{
		}
		ᜃ(get_Count(), index);
		this.ᜀ(index, item);
	}

	public void RemoveAt(int index)
	{
		if (true)
		{
		}
		ᜂ(get_Count(), index);
		ᜃ(index);
	}

	public int IndexOf(ᜀ item)
	{
		int result = default;
		switch (0)
		{
		default:
			{
				EqualityComparer<ᜀ> equalityComparer = EqualityComparer<ᜀ>.Default;
				int num = 0;
				IEnumerator<ᜀ> enumerator = GetEnumerator();
				try
				{
					int num2 = 3;
					bool flag = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							break;
						default:
							num2 = 2;
							continue;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 7;
								continue;
							}
							ᜀ current = enumerator.Current;
							flag = equalityComparer.Equals(item, current);
							num2 = 1;
							continue;
						}
						case 1:
							if (flag)
							{
								num2 = 0;
								continue;
							}
							num++;
							num2 = 6;
							continue;
						case 0:
							result = num;
							num2 = 4;
							continue;
						case 4:
							goto end_IL_0029;
						case 7:
							num2 = 5;
							continue;
						}
						break;
					}
					goto IL_0021;
					end_IL_0029:;
				}
				finally
				{
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						default:
							if (true)
							{
							}
							if (enumerator != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							enumerator.Dispose();
							num2 = 1;
							continue;
						case 1:
							break;
						}
						break;
					}
				}
				goto IL_011c;
			}
			IL_0021:
			result = -1;
			goto IL_011c;
			IL_011c:
			return result;
		}
	}

	private void ᜆ(ᜀ A_0)
	{
		this.ᜀ(get_Count(), A_0);
	}

	void ICollection<ᜀ>.Add(ᜀ A_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜆ
		this.ᜆ(A_0);
	}

	private bool ᜄ(ᜀ A_0)
	{
		return this.Contains(A_0, null);
	}

	bool ICollection<ᜀ>.Contains(ᜀ A_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜄ
		return this.ᜄ(A_0);
	}

	private void ᜀ(ᜀ[] A_0, int A_1)
	{
		int a_ = 13;
		switch (0)
		{
		}
		int count = default;
		int num2 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0 == null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (flag)
					{
						num = 3;
						continue;
					}
					count = get_Count();
					global::ᜂ<ᜀ>.ᜀ(A_0.Length, A_1, count);
					num2 = 0;
					num = 1;
					continue;
				case 3:
					throw new ArgumentNullException(Individual.b("苢韤闦裨鋪", a_), Individual.b("ꋢ韤闦裨鋪췬蛮苰폲鯴苶闸韺", a_));
				case 1:
				case 4:
					flag2 = num2 != count;
					num = 5;
					continue;
				case 5:
					if (flag2)
					{
						A_0[A_1 + num2] = get_Item(num2);
						num2++;
						num = 4;
					}
					else
					{
						num = 0;
					}
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	void ICollection<ᜀ>.CopyTo(ᜀ[] A_0, int A_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜀ
		this.ᜀ(A_0, A_1);
	}

	public bool Remove(ᜀ item)
	{
		bool result = default;
		while (true)
		{
			int num = IndexOf(item);
			bool flag = num == -1;
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 1:
					if (flag)
					{
						num2 = 2;
						continue;
					}
					ᜃ(num);
					result = true;
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 2:
					result = false;
					num2 = 0;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	[IteratorStateMachine(typeof(global::ᜂ<>.ᜀ))]
	public IEnumerator<ᜀ> GetEnumerator()
	{
		return new global::ᜂ<ᜀ>.ᜀ(0)
		{
			ᜂ = this
		};
	}

	private IEnumerator ᜏ()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜏ
		return this.ᜏ();
	}

	private bool ᜀ(object A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool result = default;
		Type typeFromHandle = default;
		bool isInterface = default;
		bool flag3 = default;
		bool flag4 = default;
		while (true)
		{
			bool flag = A_0 is ᜀ;
			int num = 22;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 22:
					if (flag)
					{
						num = 3;
						continue;
					}
					flag2 = A_0 == null;
					num = 8;
					continue;
				case 1:
					num2 = 0;
					goto IL_01c0;
				case 6:
					result = true;
					num = 10;
					continue;
				case 9:
					num = 12;
					continue;
				case 12:
					num3 = ((!typeFromHandle.IsPointer) ? 1 : 0);
					goto IL_01e3;
				case 2:
					result = true;
					if (true)
					{
					}
					num = 21;
					continue;
				case 8:
					if (flag2)
					{
						num = 0;
						continue;
					}
					goto case 11;
				case 14:
					num = 5;
					continue;
				case 5:
					num2 = ((typeFromHandle.GetGenericTypeDefinition() == typeof(Nullable<>)) ? 1 : 0);
					goto IL_01c0;
				case 11:
					result = false;
					num = 17;
					continue;
				case 15:
					num = ((!isInterface) ? 13 : 6);
					continue;
				case 0:
					typeFromHandle = typeof(ᜀ);
					num = 23;
					continue;
				case 23:
					num = ((!typeFromHandle.IsClass) ? 19 : 9);
					continue;
				case 4:
					num = (flag3 ? 2 : 11);
					continue;
				case 7:
					if (!flag4)
					{
						isInterface = typeFromHandle.IsInterface;
						num = 15;
					}
					else
					{
						num = 20;
					}
					continue;
				case 3:
					result = true;
					num = 18;
					continue;
				case 19:
					num3 = 0;
					goto IL_01e3;
				case 20:
					result = true;
					num = 16;
					continue;
				case 13:
					num = ((!typeFromHandle.IsGenericType) ? 1 : 14);
					continue;
				case 10:
				case 16:
				case 17:
				case 18:
				case 21:
					{
						return result;
					}
					IL_01c0:
					flag3 = (byte)num2 != 0;
					num = 4;
					continue;
					IL_01e3:
					flag4 = (byte)num3 != 0;
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	private int ᜄ(object A_0)
	{
		int a_ = 2;
		int result = default;
		while (true)
		{
			bool flag = !this.ᜀ(A_0);
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					ᜃ((ᜀ)A_0);
					result = get_Count() - 1;
					num = 1;
					continue;
				case 1:
					if (true)
					{
					}
					return result;
				case 0:
					throw new ArgumentException(Individual.b("釗껙맛돝샟诡韣웥蛧藩飫컭鿯铱퓳苵郷鿹\udcfb鷽濿瀁瘃挅欇縉Ⰻ稍椏我焓㠕", a_), Individual.b("껗믙냛ꯝ藟", a_));
				}
				break;
			}
		}
	}

	int IList.Add(object A_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜄ
		return this.ᜄ(A_0);
	}

	private bool ᜂ(object A_0)
	{
		int a_ = 13;
		if (true)
		{
		}
		bool result = default;
		while (true)
		{
			bool flag = !this.ᜀ(A_0);
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = this.Contains((ᜀ)A_0);
					num = 1;
					continue;
				case 2:
					throw new ArgumentException(Individual.b("ꫢ釤苦蓨쯪蓬鳮퇰鷲髴菶\ud9f8铺鯼\udffe甀欂怄✆樈搊缌紎琐瀒愔㜖洘戚洜稞༠", a_), Individual.b("闢蓤详鳨軪", a_));
				case 1:
					return result;
				}
				break;
			}
		}
	}

	bool IList.Contains(object A_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜂ
		return this.ᜂ(A_0);
	}

	private int ᜃ(object A_0)
	{
		int a_ = 6;
		int result = default;
		while (true)
		{
			bool flag = !this.ᜀ(A_0);
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					result = IndexOf((ᜀ)A_0);
					num = 0;
					continue;
				case 1:
					throw new ArgumentException(Individual.b("闛ꫝ藟迡쓣迥鯧쫩苫臭蓯틱鯳郵\ud8f7軹铻鯽\u20ff愁欃琅稇漉漋稍』昑洓昕紗㐙", a_), Individual.b("ꫛ뿝賟韡臣", a_));
				case 0:
					return result;
				}
				break;
			}
		}
	}

	int IList.IndexOf(object A_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜃ
		return this.ᜃ(A_0);
	}

	private void ᜂ(int A_0, object A_1)
	{
		int a_ = 7;
		if (!this.ᜀ(A_1))
		{
			if (true)
			{
			}
			throw new ArgumentException(Individual.b("铜ꯞ蓠転엤軦髨쯪菬胮藰폲髴釶\ud9f8迺闼髾℀怂樄甆笈渊渌笎ㄐ朒气朖簘㔚", a_), Individual.b("ꯜ뻞跠離胤", a_));
		}
		Insert(A_0, (ᜀ)A_1);
	}

	void IList.Insert(int A_0, object A_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜂ
		this.ᜂ(A_0, A_1);
	}

	[SpecialName]
	private bool ᜌ()
	{
		return false;
	}

	bool IList.get_IsFixedSize()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜌ
		return this.ᜌ();
	}

	[SpecialName]
	private bool ᜑ()
	{
		return false;
	}

	bool IList.get_IsReadOnly()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜑ
		return this.ᜑ();
	}

	private void ᜅ(object A_0)
	{
		int a_ = 1;
		if (!this.ᜀ(A_0))
		{
			if (true)
			{
			}
			throw new ArgumentException(Individual.b("黖귘뻚냜\uffde裠郢엤触蛨鿪췬胮韰폲致鿶鳸\udbfa黼郾猀焂怄搆紈⬊礌瘎愐瘒㬔", a_), Individual.b("ꇖ룘럚\ua8dc뫞", a_));
		}
		Remove((ᜀ)A_0);
	}

	void IList.Remove(object A_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜅ
		this.ᜅ(A_0);
	}

	[SpecialName]
	private object ᜇ(int A_0)
	{
		return get_Item(A_0);
	}

	object IList.get_Item(int A_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜇ
		return this.ᜇ(A_0);
	}

	[SpecialName]
	private void ᜀ(int A_0, object A_1)
	{
		int a_ = 6;
		if (!this.ᜀ(A_1))
		{
			if (true)
			{
			}
			throw new ArgumentException(Individual.b("闛ꫝ藟迡쓣迥鯧쫩苫臭蓯틱鯳郵\ud8f7軹铻鯽\u20ff愁欃琅稇漉漋稍』昑洓昕紗㐙", a_), Individual.b("ꫛ뿝賟韡臣", a_));
		}
		set_Item(A_0, (ᜀ)A_1);
	}

	void IList.set_Item(int A_0, object A_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜀ
		this.ᜀ(A_0, A_1);
	}

	private void ᜀ(Array A_0, int A_1)
	{
		int a_ = 8;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = default;
			bool flag2 = default;
			while (true)
			{
				bool flag = A_0 == null;
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (flag)
						{
							num = 1;
							continue;
						}
						global::ᜂ<ᜀ>.ᜀ(A_0.Length, A_1, get_Count());
						num2 = 0;
						num = 4;
						continue;
					case 3:
						try
						{
							A_0.SetValue(get_Item(num2), A_1 + num2);
						}
						catch (InvalidCastException innerException)
						{
							throw new ArgumentException(Individual.b("髝藟釡郣迥蛧诩飫蟭鿯鳱퓳韵諷裹鷻蟽\u20ff欁眃★朇氉Ⰻ服縏焑笓搕樗缙缛樝\u001f嘡崣嘥䴧Щ", a_), innerException);
						}
						num2++;
						num = 5;
						continue;
					case 4:
					case 5:
						flag2 = num2 != get_Count();
						num = 2;
						continue;
					case 2:
						num = (flag2 ? 3 : 0);
						continue;
					case 0:
						return;
					case 1:
						throw new ArgumentNullException(Individual.b("뿝鋟郡藣鿥", a_), Individual.b("髝藟釡郣迥蛧诩飫蟭鿯鳱퓳韵諷裹鷻蟽\u20ff愁攃栅昇攉砋⸍爏眑㐓砕洗瘙瀛〝", a_));
					}
					break;
				}
			}
		}
		}
	}

	void ICollection.CopyTo(Array A_0, int A_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜀ
		this.ᜀ(A_0, A_1);
	}

	[SpecialName]
	private bool ᜉ()
	{
		return false;
	}

	bool ICollection.get_IsSynchronized()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜉ
		return this.ᜉ();
	}

	[SpecialName]
	private object ᜈ()
	{
		return this;
	}

	object ICollection.get_SyncRoot()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜈ
		return this.ᜈ();
	}

	private static void ᜃ(int A_0, int A_1)
	{
		int a_ = 12;
		bool flag = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num = ((A_1 < 0) ? 4 : 5);
					continue;
				case 5:
					num = 0;
					continue;
				case 0:
					num2 = ((A_1 > A_0) ? 1 : 0);
					goto IL_0095;
				case 3:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (true)
					{
					}
					throw new ArgumentOutOfRangeException(Individual.b("诡諣若跧鋩", a_), Individual.b("ꯡ諣郥觧蛩藫諭탯鳱釳臵\ud8f7鏹鋻髽旿稁␃", a_) + A_1 + Individual.b("싡苣觥髧쫩鿫臭藯胱音鏵\ud8f7雹駻都柿瘁氃★", a_) + A_0);
				case 4:
					{
						num2 = 1;
						goto IL_0095;
					}
					IL_0095:
					flag = (byte)num2 != 0;
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	private static void ᜂ(int A_0, int A_1)
	{
		int a_ = 12;
		bool flag = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					if (A_1 >= 0)
					{
						if (true)
						{
						}
						num = 4;
					}
					else
					{
						num = 5;
					}
					continue;
				case 4:
					num = 3;
					continue;
				case 3:
					num2 = ((A_1 >= A_0) ? 1 : 0);
					goto IL_00a0;
				case 2:
					throw new ArgumentOutOfRangeException(Individual.b("诡諣若跧鋩", a_), Individual.b("ꯡ諣郥觧蛩藫諭탯韱賳鿵请軹闻都柿∁洃栅氇漉琋⸍", a_) + A_1 + Individual.b("싡苣觥髧쫩鿫臭藯胱音鏵\ud8f7雹駻都柿瘁氃★", a_) + A_0);
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					{
						num2 = 1;
						goto IL_00a0;
					}
					IL_00a0:
					flag = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	private static void ᜀ(int A_0, int A_1, int A_2)
	{
		int a_ = 10;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = A_1 < 0;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 3;
						continue;
					}
					flag2 = A_2 < 0;
					num = 4;
					continue;
				case 2:
					if (flag3)
					{
						num = 5;
						continue;
					}
					if (1 == 0)
					{
					}
					return;
				case 0:
					throw new ArgumentOutOfRangeException(Individual.b("菟跡釣裥鳧", a_), Individual.b("꧟賡鋣蟥蓧菩裫컭鏯鷱至飵賷\udaf9", a_) + A_2);
				case 3:
					throw new ArgumentOutOfRangeException(Individual.b("迟蓡苣闥跧黩", a_), Individual.b("꧟賡鋣蟥蓧菩裫컭鿯铱鋳藵鷷軹\udcfb", a_) + A_1);
				case 5:
					throw new ArgumentException(Individual.b("꧟賡鋣蟥蓧菩裫컭鿯铱鋳藵鷷軹\udcfb훽", a_) + A_1 + Individual.b("짟싡诣铥죧觩菫鯭黯蛱퓳\uddf5\ud8f7틹", a_) + A_2 + Individual.b("짟싡苣觥髧쫩鿫臭藯胱音鏵\ud8f7雹駻都柿瘁氃★", a_) + A_0);
				case 4:
					if (!flag2)
					{
						flag3 = A_0 - A_1 < A_2;
						num = 2;
					}
					else
					{
						num = 0;
					}
					continue;
				}
				break;
			}
		}
	}

	[SpecialName]
	private bool ᜆ()
	{
		return get_Count() == 0;
	}

	[SpecialName]
	private bool ᜅ()
	{
		return get_Count() == ᜍ();
	}

	[SpecialName]
	private bool ᜄ()
	{
		if (true)
		{
		}
		return this.ᜂ > ᜍ() - get_Count();
	}

	[SpecialName]
	public int ᜍ()
	{
		return this.ᜁ.Length;
	}

	[SpecialName]
	public void ᜈ(int A_0)
	{
		int a_ = 13;
		switch (0)
		{
		}
		bool flag4 = default;
		ᜀ[] destinationArray = default;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = A_0 < 1;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					flag4 = A_0 < get_Count();
					num = 5;
					continue;
				case 11:
				{
					int num2 = ᜍ() - this.ᜂ;
					Array.Copy(this.ᜁ, this.ᜂ, destinationArray, 0, num2);
					Array.Copy(this.ᜁ, 0, destinationArray, num2, get_Count() - num2);
					num = 9;
					continue;
				}
				case 10:
					num = 6;
					continue;
				case 6:
					return;
				case 5:
					if (flag4)
					{
						num = 3;
						continue;
					}
					flag2 = A_0 == this.ᜁ.Length;
					num = 0;
					continue;
				case 1:
					throw new ArgumentOutOfRangeException(Individual.b("闢蓤详鳨軪", a_), Individual.b("ꃢ蓤韦裨裪蓬鯮裰폲飴苶諸迺\uddfc鷾搀⌂戄甆氈樊礌樎挐㌒愔编砘甚㴜⼞༠", a_));
				case 7:
					if (!flag3)
					{
						Array.Copy(this.ᜁ, this.ᜂ, destinationArray, 0, get_Count());
						num = 4;
					}
					else
					{
						num = 11;
					}
					continue;
				case 4:
				case 9:
					this.ᜁ = destinationArray;
					this.ᜂ = 0;
					num = 8;
					continue;
				case 8:
					return;
				case 0:
					if (!flag2)
					{
						destinationArray = new ᜀ[A_0];
						flag3 = ᜄ();
						if (true)
						{
						}
						num = 7;
					}
					else
					{
						num = 10;
					}
					continue;
				case 3:
					throw new InvalidOperationException(Individual.b("ꃢ蓤韦裨裪蓬鯮裰폲雴零韸闺鋼课℀愂怄✆稈渊礌⼎攐簒㔔瘖㤘洚簜猞吠䘢Ԥ䬦䰨堪帬༮䔰嬲吴夶\u1938砺刼䨾⽀㝂", a_));
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int get_Count()
	{
		return this.ᜃ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void ᜆ(int A_0)
	{
		this.ᜃ = A_0;
	}

	private int ᜅ(int A_0)
	{
		int result = (A_0 + this.ᜂ) % ᜍ();
		if (true)
		{
		}
		return result;
	}

	private ᜀ ᜄ(int A_0)
	{
		if (true)
		{
		}
		return this.ᜁ[ᜅ(A_0)];
	}

	private void ᜂ(int A_0, ᜀ A_1)
	{
		this.ᜁ[ᜅ(A_0)] = A_1;
	}

	private void ᜀ(int A_0, ᜀ A_1)
	{
		bool flag2 = default;
		while (true)
		{
			this.ᜀ();
			bool flag = A_0 == 0;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 0;
						continue;
					}
					flag2 = A_0 == get_Count();
					num = 2;
					continue;
				case 1:
					ᜂ(A_1);
					num = 6;
					continue;
				case 6:
					return;
				case 2:
					if (flag2)
					{
						num = 1;
						continue;
					}
					this.ᜀ(A_0, (IEnumerable<ᜀ>)new ᜀ[1] { A_1 }, 1);
					num = 3;
					continue;
				case 0:
					this.ᜀ(A_1);
					if (true)
					{
					}
					num = 5;
					continue;
				case 5:
					return;
				case 3:
					return;
				}
				break;
			}
		}
	}

	private void ᜃ(int A_0)
	{
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0 == 0;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 0;
						continue;
					}
					flag2 = A_0 == get_Count() - 1;
					num = 1;
					continue;
				case 4:
					ᜃ();
					num = 6;
					continue;
				case 1:
					if (flag2)
					{
						num = 4;
						continue;
					}
					this.ᜀ(A_0, 1);
					num = 2;
					continue;
				case 0:
					ᜂ();
					num = 5;
					continue;
				case 2:
				case 5:
				case 6:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private int ᜂ(int A_0)
	{
		int num = this.ᜂ;
		this.ᜂ += A_0;
		this.ᜂ %= ᜍ();
		int result = num;
		if (true)
		{
		}
		return result;
	}

	private int ᜀ(int A_0)
	{
		int result = default;
		while (true)
		{
			this.ᜂ -= A_0;
			bool flag = this.ᜂ < 0;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 3;
				case 3:
					result = this.ᜂ;
					num = 0;
					continue;
				case 1:
					this.ᜂ += ᜍ();
					num = 3;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	private void ᜂ(ᜀ A_0)
	{
		if (true)
		{
		}
		this.ᜁ[ᜅ(get_Count())] = A_0;
		int a_ = get_Count() + 1;
		ᜆ(a_);
	}

	private void ᜀ(ᜀ A_0)
	{
		if (true)
		{
		}
		this.ᜁ[this.ᜀ(1)] = A_0;
		int a_ = get_Count() + 1;
		ᜆ(a_);
	}

	private ᜀ ᜃ()
	{
		if (true)
		{
		}
		ᜀ result = this.ᜁ[ᜅ(get_Count() - 1)];
		int a_ = get_Count() - 1;
		ᜆ(a_);
		return result;
	}

	private ᜀ ᜂ()
	{
		if (true)
		{
		}
		int a_ = get_Count() - 1;
		ᜆ(a_);
		return this.ᜁ[ᜂ(1)];
	}

	private void ᜀ(int A_0, IEnumerable<ᜀ> A_1, int A_2)
	{
		switch (0)
		{
		}
		int num2 = default;
		int num3 = default;
		IEnumerator<ᜀ> enumerator = default;
		int num7 = default;
		int num4 = default;
		int num5 = default;
		int num6 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0 < get_Count() / 2;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					if (flag)
					{
						num = 4;
						continue;
					}
					int num8 = get_Count() - A_0;
					num2 = A_0 + A_2;
					num3 = num8 - 1;
					if (true)
					{
					}
					num = 12;
					continue;
				}
				case 6:
					num = 11;
					continue;
				case 10:
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								num = 2;
								continue;
							case 2:
								if (enumerator.MoveNext())
								{
									ᜀ current = enumerator.Current;
									this.ᜁ[ᜅ(num7)] = current;
									num7++;
									num = 4;
								}
								else
								{
									num = 3;
								}
								continue;
							case 3:
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					ᜆ(get_Count() + A_2);
					return;
				case 4:
					num4 = A_0;
					num5 = ᜍ() - A_2;
					num6 = 0;
					num = 3;
					continue;
				case 5:
				case 11:
					num7 = A_0;
					enumerator = A_1.GetEnumerator();
					num = 10;
					continue;
				case 0:
				case 3:
					flag3 = num6 != num4;
					num = 2;
					continue;
				case 2:
					if (flag3)
					{
						this.ᜁ[ᜅ(num5 + num6)] = this.ᜁ[ᜅ(num6)];
						num6++;
						num = 0;
					}
					else
					{
						num = 9;
					}
					continue;
				case 8:
				case 12:
					flag2 = num3 != -1;
					num = 7;
					continue;
				case 7:
					if (flag2)
					{
						this.ᜁ[ᜅ(num2 + num3)] = this.ᜁ[ᜅ(A_0 + num3)];
						num3--;
						num = 8;
					}
					else
					{
						num = 6;
					}
					continue;
				case 9:
					this.ᜀ(A_2);
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ(int A_0, int A_1)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag5 = default;
		int num3 = default;
		int num2 = default;
		bool flag4 = default;
		int num6 = default;
		int num5 = default;
		int num4 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0 == 0;
			int num = 16;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (flag)
					{
						num = 11;
						continue;
					}
					flag3 = A_0 == get_Count() - A_1;
					num = 7;
					continue;
				case 0:
				case 6:
					flag5 = num3 != -1;
					num = 10;
					continue;
				case 10:
					if (!flag5)
					{
						if (true)
						{
						}
						num = 18;
					}
					else
					{
						this.ᜁ[ᜅ(num2 + num3)] = this.ᜁ[ᜅ(num3)];
						num3--;
						num = 0;
					}
					continue;
				case 3:
					ᜆ(get_Count() - A_1);
					num = 2;
					continue;
				case 2:
					return;
				case 17:
					num = 12;
					continue;
				case 7:
					if (flag3)
					{
						num = 3;
						continue;
					}
					flag4 = A_0 + A_1 / 2 < get_Count() / 2;
					num = 13;
					continue;
				case 12:
				case 14:
					ᜆ(get_Count() - A_1);
					num = 4;
					continue;
				case 4:
					return;
				case 13:
					if (!flag4)
					{
						num6 = get_Count() - A_1 - A_0;
						num5 = A_0 + A_1;
						num4 = 0;
						num = 9;
					}
					else
					{
						num = 1;
					}
					continue;
				case 8:
				case 9:
					flag2 = num4 != num6;
					num = 5;
					continue;
				case 5:
					if (flag2)
					{
						this.ᜁ[ᜅ(A_0 + num4)] = this.ᜁ[ᜅ(num5 + num4)];
						num4++;
						num = 8;
					}
					else
					{
						num = 17;
					}
					continue;
				case 18:
					ᜂ(A_1);
					num = 14;
					continue;
				case 11:
					ᜂ(A_1);
					ᜆ(get_Count() - A_1);
					num = 15;
					continue;
				case 15:
					return;
				case 1:
					num2 = A_1;
					num3 = A_0 - 1;
					num = 6;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		while (true)
		{
			bool flag = ᜅ();
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					return;
				case 2:
					ᜈ(ᜍ() * 2);
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	public void ᜃ(ᜀ A_0)
	{
		this.ᜀ();
		ᜂ(A_0);
	}

	public void ᜅ(ᜀ A_0)
	{
		this.ᜀ();
		this.ᜀ(A_0);
	}

	public void ᜀ(int A_0, IEnumerable<ᜀ> A_1)
	{
		bool flag2 = default;
		while (true)
		{
			int num = A_1.Count();
			ᜃ(get_Count(), A_0);
			bool flag = num > ᜍ() - get_Count();
			int num2 = 6;
			while (true)
			{
				switch (num2)
				{
				case 6:
					if (flag)
					{
						num2 = 4;
						continue;
					}
					goto case 3;
				case 2:
					num2 = 5;
					continue;
				case 5:
					return;
				case 3:
					flag2 = num == 0;
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 1:
					if (flag2)
					{
						num2 = 2;
						continue;
					}
					this.ᜀ(A_0, A_1, num);
					num2 = 0;
					continue;
				case 4:
					ᜈ(checked(get_Count() + num));
					num2 = 3;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public void ᜄ(int A_0, int A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			global::ᜂ<ᜀ>.ᜀ(get_Count(), A_0, A_1);
			bool flag = A_1 == 0;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 0;
						continue;
					}
					this.ᜀ(A_0, A_1);
					num = 1;
					continue;
				case 1:
					return;
				case 0:
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public ᜀ ᜐ()
	{
		int a_ = 15;
		ᜀ result = default;
		while (true)
		{
			bool flag = ᜆ();
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						if (true)
						{
						}
						num = 0;
					}
					else
					{
						result = ᜃ();
						num = 1;
					}
					continue;
				case 0:
					throw new InvalidOperationException(Individual.b("뇤迦賨쯪觬諮胰蛲郴ퟶ郸裺\uddfc髾氀猂焄縆✈", a_));
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public ᜀ ᜎ()
	{
		int a_ = 3;
		if (true)
		{
		}
		ᜀ result = default;
		while (true)
		{
			bool flag = ᜆ();
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = ᜂ();
					num = 1;
					continue;
				case 2:
					throw new InvalidOperationException(Individual.b("跘돚룜\uffde藠蛢铤鋦賨쯪蓬鳮퇰雲飴蟶跸苺폼", a_));
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public void Clear()
	{
		this.ᜂ = 0;
		ᜆ(0);
	}
}
