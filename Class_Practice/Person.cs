using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Practice
{
    internal class Person
    {
        //変数
        protected string name; //キャラの名前
        protected int level;
        protected int hp;
        protected string info = "ただの村人";

        //リスト所持アイテム
        public List<string> items = new List<string>();

        //実体化した時に基本的な情報は入るように設計
        //引数なしコンストラクタという
        public Person()
        {
            name = "イッパンジーン";
            level = 1;
            hp = 100;
        }

        //引数ありコンストラクタ
        public Person(string n, int h)
        {
            name = n;
            level = 1;
            hp = h;
        }

        //命令(メソッド)
        //そのキャラの情報を表示するメソッド
        public void InfoDisplay()
        {
            Console.WriteLine("------------------");
            Console.WriteLine("名前：" + name);
            Console.WriteLine("レベル：" + level);
            Console.WriteLine("体力：" + hp);
            Console.WriteLine(info);
        }

        //メンバ変数に干渉
        //名前を変更するメソッド
        public void NameSet(string value)
        {
            name = value;
        }

        //HPを変更するメソッド
        public void HPSet(int value)
        {
            hp = value;
        }

        //メンバ変数に干渉するためのプロパティ
        //Nameという言い方ならnameに干渉できるように設計
        public string Name
        {
            get { return name; }  //読み取り機能　本来不干渉のnameの値をリターン（ゲット）します
            set { name = value; }  //書き込み機能　本来不干渉のnameに「Nameに代入された」値をセットします
        }

        //技をひとつ公表するメソッド
        //オーバーロードして引数あり、引数なし 2種類作っておく
        //継承先でオーバーライドのためにvirtual
        public virtual void AttackInfo(int x)
        {
            switch (x)
            {
                case 1:
                    Console.WriteLine("技：必殺の右ストレート");
                    break;
                default:
                    Console.WriteLine("技：渾身のタックル");
                    break;
            }
        }

        public virtual void AttackInfo()
        {
            Console.WriteLine("渾身のタックル");
        }
    }
}
