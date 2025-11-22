using APIHS.Models;
using System.Net.Http;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace APIHS.Repositories
{
    public class ProductRepository
    {
        private readonly List<Product> _products = new List<Product>
        {
            new Product
            {
                Image= "https://www.brides.com/thmb/KHxuBRgVePqnHhGgq4G2j4RnHi0=/750x0/filters:no_upscale():max_bytes(150000):strip_icc():format(webp)/platinum-wedding-rings-5090041_blue_nile_signature_V2-cefa275d421c436fbd98ccd0f73f8fc0.png",
                Name= "Rings",
                Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
                MoreImages= new List<string>
                {
                    "https://jackkelege.com/wp-content/uploads/2022/05/jack-kelege-hidden-halo-engagement-ring-kgr1280.jpg",
                    "https://jackkelege.com/wp-content/uploads/2022/05/jack-kelege-secret-stone-engagement-ring-kgr1280.jpeg",
                    "https://jackkelege.com/wp-content/uploads/2022/05/kgr1280r.jpg",
                    "https://jackkelege.com/wp-content/uploads/2022/06/jack-kelege-yellow-gold-engagement-ring-kgr1282y-front.jpg",
                    "https://jackkelege.com/wp-content/uploads/2022/06/jack-kelege-kgr1282.jpg"
                },
                Type= "Regular",
                Color= "Silver",
                Material= "Platinum",
                Brand= "XYZ",
                Price= "$10.00",
                Stock= "154 pieces",
                Desc= "Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."
            },
            new Product
            {
                Image= "https://as2.ftcdn.net/v2/jpg/08/09/42/87/1000_F_809428770_9qWkw9wHlJi0Ev6kfN45EkzAHUWtNrDo.jpg",
                Name= "Leather Wallets",
                Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
                MoreImages = new List<string>
                {
                    "https://as1.ftcdn.net/v2/jpg/02/59/93/96/1000_F_259939641_SJvnYJTr4bD3NviDThZ6DV2bBcmA3IhM.jpg",
                    "https://as2.ftcdn.net/v2/jpg/08/30/89/39/1000_F_830893924_0DC8e2dbZip5D3grTMbmqfaAUA32slLS.jpg",
                    "https://as1.ftcdn.net/v2/jpg/06/32/71/08/1000_F_632710805_vZqCJyiL6TAWYnTptmop5m6ZK79j0lMj.jpg",
                    "https://as1.ftcdn.net/v2/jpg/05/80/05/96/1000_F_580059640_OpIhQvKknACo6jEQhTYhtLb9H9A16MeD.webp",
                    "https://as1.ftcdn.net/v2/jpg/00/33/20/18/1000_F_33201841_M5JGExKseeaEMYmBnEcYRU0H5rNaR2je.jpg"
                },
                Type= "Regular",
                Color= "Brown",
                Material= "Leather",
                Brand= "HBA",
                Price= "$50.00",
                Stock= "100 pieces",
                Desc= "Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."
            },
            new Product
            {
                Image= "https://as1.ftcdn.net/v2/jpg/00/64/03/24/1000_F_64032430_WsjOzLnVu2lts7yEQhEC7z1bDNgwtyyF.jpg",
                Name= "Smart Watches",
                Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
                MoreImages = new List<string>
                {
                    "https://as1.ftcdn.net/v2/jpg/02/83/48/86/1000_F_283488692_3kdoqzsGJZqmTi3PaJQAvRXtFH9BDe87.jpg",
                    "https://as1.ftcdn.net/v2/jpg/02/83/48/86/1000_F_283488618_stkiw9GiwXVhXdQ17FmwnivRcHd3WfNF.jpg",
                    "https://as2.ftcdn.net/v2/jpg/01/53/01/33/1000_F_153013308_5GCzGlTi0KygdEZjHLdGMipn4b3Z5mc0.jpg",
                    "https://as1.ftcdn.net/v2/jpg/05/10/65/06/1000_F_510650617_Ce0bkvLd2Vh8WUo52u6JCcSOQhQw8Iaq.jpg",
                    "https://as1.ftcdn.net/v2/jpg/00/85/51/56/1000_F_85515668_dbMmOjChn3nNgpl8vKlQ7IXtHgboiuPB.jpg"
                },
                Type= "Regular",
                Color= "Black",
                Material= "Silver,Plastic",
                Brand= "T11",
                Price= "$100.00",
                Stock= "80 pieces",
                Desc= "Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."
            },
            new Product
            {
                Image= "https://www.imprimeriemontreal.com/images/content/Montreal-T-shirts.png",
                Name= "T shirts",
                Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
                MoreImages = new List<string>
                {
                    "https://as2.ftcdn.net/v2/jpg/07/07/46/63/1000_F_707466339_LRDh31dPODDmcRYjBtWi4WWmIhUMhp4h.webp",
                    "https://as2.ftcdn.net/v2/jpg/05/45/58/55/1000_F_545585531_I8H6XOysIsv2TyQxM1QJyzBbhFgldPhm.webp",
                    "https://as2.ftcdn.net/v2/jpg/07/03/69/61/1000_F_703696159_ytgZtDVruAMfNm3LTvFs4eB6pe36f4es.webp",
                    "https://as1.ftcdn.net/v2/jpg/05/98/09/12/1000_F_598091229_oiFpbUlRzTB3DvEtgksUUxsmYJ5jZlmY.webp",
                    "https://as1.ftcdn.net/v2/jpg/08/45/29/90/1000_F_845299089_00hPBNak0G9v9HfcZ2YXXEzEVIQtCVGG.jpg"
                },
                Type= "Regular",
                Color= "Black",
                Material= "Cotton, Jeans",
                Brand= "Reebook",
                Price= "$15.00",
                Stock= "200 pieces",
                Desc= "Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."
            },
            new Product
            {
                Image= "https://as1.ftcdn.net/v2/jpg/06/20/68/84/1000_F_620688479_UE9veDFHwgvdZzr9o1ggVhVLs2p6oM7q.jpg",
                Name= "Trousers",
                Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
                MoreImages = new List<string>
                {
                    "https://as2.ftcdn.net/v2/jpg/07/08/01/07/1000_F_708010729_g0dakfPM4ODG3kpr6flnqkfv21vSCER8.jpg",
                    "https://as1.ftcdn.net/v2/jpg/06/95/82/24/1000_F_695822437_OI7oz5g8A3LSsjzZjjQQ7ZkqZxHUpTBS.webp",
                    "https://as1.ftcdn.net/v2/jpg/06/96/54/88/1000_F_696548889_6r5aXJX4EHtzrV3FwFb3Iq3X5BiyNWrW.webp",
                    "https://as1.ftcdn.net/v2/jpg/06/95/82/24/1000_F_695822434_L69HRGVikEJLr1pLfoFL6poECtFKZRCZ.webp",
                    "https://as1.ftcdn.net/v2/jpg/06/91/36/82/1000_F_691368251_7kL4JkA0qXM5OI7t9qJpacl5A2rbMZQg.webp"
                },
                Type= "Regular",
                Color= "Gray",
                Material= "Denim",
                Brand= "TTN",
                Price= "$45.00",
                Stock= "95 pieces",
                Desc= "Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."
            },
            new Product
            {


            Image= "https://as2.ftcdn.net/v2/jpg/06/79/46/59/1000_F_679465970_OJZnbnEzNpLnEU5HgK66EGOQnvwhitNB.jpg",
  Name= "Bags",
  Description = "Some quick example text to build on the card title and make up the bulk of the card's content.",
  MoreImages= new List<string>{


    "https://as2.ftcdn.net/v2/jpg/02/76/47/25/1000_F_276472512_1H6KCchUgtdafTwy6elHaRyBK7dvPFeH.jpg",
    "https://as2.ftcdn.net/v2/jpg/08/08/97/37/1000_F_808973732_W3IJx7ObiliAu1HLQVWuuVPToR3eKkHs.webp",
    "https://as2.ftcdn.net/v2/jpg/07/61/17/03/1000_F_761170388_gybUG0Nh54enqqscW8j45DKYJtA8PGA5.webp",
    "https://as1.ftcdn.net/v2/jpg/06/60/55/98/1000_F_660559898_Df42BnG9aFrpm1V9dFJCZJL4LVt4zooI.webp",
    "https://as2.ftcdn.net/v2/jpg/06/81/35/95/1000_F_681359530_S16lmXwlzNfQwkS0UIm5Rm3pmq73nSHW.jpg"
  },
     Type= "Regular",
     Color= "Blue",
     Material= " cotton",
     Brand= " Reebok",
     Price= "$30.00",
     Stock= "120 pieces",
     Desc= " Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."

},
            new Product
{
  Image= "https://media.istockphoto.com/id/664895508/photo/blank-baseball-cap-color-red.jpg?s=1024x1024&w=is&k=20&c=udPab41MzlUa1l3-6om1UN0WLkZqSBZcZRkJvN3wMgE=",
  Name= "Caps",
  Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
  MoreImages= new List<string>{

    "https://as2.ftcdn.net/v2/jpg/06/93/71/03/1000_F_693710311_dEn68kHegFx8kLwEIXoS4WQvzuEoXhQY.webp",
    "https://as1.ftcdn.net/v2/jpg/06/00/75/64/1000_F_600756445_bwje8y7Xv2nulPlsv37ls0sUeXMI8stE.jpg",
    "https://as2.ftcdn.net/v2/jpg/04/54/42/41/1000_F_454424156_WXgeNSDISjAT6pjK14dhio2WOphrf3Qa.jpg",
    "https://as1.ftcdn.net/v2/jpg/07/09/90/88/1000_F_709908820_9nTbW3TzOsgbGuubDzNQNbwaJnedtYAi.jpg",
    "https://as1.ftcdn.net/v2/jpg/07/31/75/56/1000_F_731755690_O6wnuM8GDFlSwsntkk1uDlDAgFIzNvue.jpg"
  },
  Type= "Regular",
  Color= "Black",
  Material= " Cotton",
  Brand= "NY",
  Price= "$25.00",
  Stock= "250 pieces",
  Desc= " Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."

},
            new Product
{
  Image= "https://media.istockphoto.com/id/1194814887/photo/apple-airpods-wireless-bluetooth-headphones-and-charging-case.jpg?s=1024x1024&w=is&k=20&c=V-oPvEdOSUhZyxaJpgZPv77T0qwBFqc9mc5UPCU60b4=",
  Name= "Ear Pods",
  Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
  MoreImages = new List<string>{

    "https://as1.ftcdn.net/v2/jpg/03/97/44/02/1000_F_397440281_RXUJ2WFxeB0K6F0dYcqul2oK3zG0tkQA.jpg",
    "https://as2.ftcdn.net/v2/jpg/03/38/69/51/1000_F_338695150_YZklecshHIglwyXg90aLnE2TdSUfeVj3.jpg",
    "https://as1.ftcdn.net/v2/jpg/08/19/77/68/1000_F_819776811_YvyybtExvWz1qAbUKuM4AwoNT1TpFImC.jpg",
    "https://as1.ftcdn.net/v2/jpg/05/82/29/06/1000_F_582290641_VReYrXkJCiMGsFXfVjkSNrJb0uNZOUhl.jpg",
    "https://as1.ftcdn.net/v2/jpg/04/61/64/22/1000_F_461642268_8mZY6zl135uRr1FzfTUL9grcL7tY3Oww.jpg"
  },
     Type= "Regular",
  Color= "Black",
  Material= " Plastic",
  Brand= " Lenovo",
  Price= "$120.00",
  Stock= "130 pieces",
  Desc= " Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."

},
             new Product
{
  Image= "https://as2.ftcdn.net/v2/jpg/05/84/41/65/1000_F_584416508_eDB9BQA99eNiJg7YOE63WY8tV57jiPI6.jpg",
  Name= "Bracelets",
  Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
  MoreImages = new List<string>{
    "https://as1.ftcdn.net/v2/jpg/08/07/47/56/1000_F_807475650_uZM779RWz4GqM0PX5PmNfCYnEzT3KTNK.jpg",
    "https://as1.ftcdn.net/v2/jpg/06/88/55/76/1000_F_688557646_JVqN0p5radlXIqlvYQsevvsCFDqbknzd.webp",
    "https://as1.ftcdn.net/v2/jpg/07/63/31/18/1000_F_763311887_5GZ3qpVPqM1Wf2bZwzH9Q3jnSgrncTbr.jpg",
    "https://as1.ftcdn.net/v2/jpg/07/63/31/10/1000_F_763311070_60rwxTr7sp7T1jS6RbzP7KlMDjpS1dxr.jpg",
    "https://as1.ftcdn.net/v2/jpg/07/63/31/18/1000_F_763311887_5GZ3qpVPqM1Wf2bZwzH9Q3jnSgrncTbr.jpg"
  },
  Type= "Regular",
  Color= "Silver",
  Material= " Gold",
  Brand= " Dazzele",
  Price= "$40.00",
  Stock= "190 pieces",
  Desc= " Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."

},
   new Product
{
  Image= "https://store.storeimages.cdn-apple.com/4668/as-images.apple.com/is/iphone-card-40-iphone15prohero-202309?wid=680&hei=528&fmt=p-jpg&qlt=95&.v=1693086290312",
  Name= "Iphones",
  Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
  MoreImages = new List<string>{

    "https://as2.ftcdn.net/v2/jpg/05/29/06/91/1000_F_529069108_iSju64bqGeSvAIjNbdPMFQZqDYEbRVDL.jpg",
    "https://as1.ftcdn.net/v2/jpg/04/95/79/54/1000_F_495795473_HupzTqXUERSCBxLpKdhbEvaXHIg66OwJ.jpg",
    "https://t3.ftcdn.net/jpg/02/94/49/46/240_F_294494620_ZN0FoFxDtRdECsaKXckLdYVok3MmW9nv.jpg",
    "https://as1.ftcdn.net/v2/jpg/08/66/11/78/1000_F_866117872_LQsuAUboAoKE5BrxIZkjYk2kMFN4VCF4.jpg",
    "https://as2.ftcdn.net/v2/jpg/04/96/82/19/1000_F_496821918_baBle1BNyTsonPcq40IbQqIT28qqwv18.jpg"
  },
  Type= "Mobile",
  Color= "Black",
  Material= "platinum",
  Brand= " Iphone",
  Price= "$300.00",
  Stock= "140 pieces",
  Desc= " Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."

},
  new Product
{
  Image= "https://i.pinimg.com/736x/58/61/3e/58613ea92fab875a49fec23e7538b0a6.jpg",
  Name= "Mobile Accessories",
  Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
  MoreImages = new List<string>{

    "https://as2.ftcdn.net/v2/jpg/01/42/34/87/1000_F_142348781_I6OPT1NpR1a4Kpyx1CFvzA3hEUUXNhtW.jpg",
    "https://as2.ftcdn.net/v2/jpg/03/64/41/07/1000_F_364410722_To5BhNoslW4QLWZ3KtkVFMckiFO0TFxn.jpg",
    "https://as2.ftcdn.net/v2/jpg/03/64/41/07/1000_F_364410756_Ev3WoDfNyxO9c9n4tYIsU5YBQWAP3UF8.jpg",
    "https://as1.ftcdn.net/v2/jpg/02/03/10/16/1000_F_203101656_Jw5d2390rf58WZlCdw25IYJCHgR6wEq5.jpg",
    "https://as2.ftcdn.net/v2/jpg/04/38/59/47/1000_F_438594789_whG007fkHvXSQz3OhusDB1Tq4iHu2Nhp.jpg"
  },
 Type= "Regular",
  Color= "Brown",
  Material= " Cotton, Jeans",
  Brand= " Reebook",
  Price= "$150.00",
  Stock= "160 pieces",
  Desc= " Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."

},
  new Product
{
  Image = "https://media.istockphoto.com/id/1352176789/photo/smart-phone-cover-mockup-on-isolated-white-background-mobile-back-cover-or-case-for-design.jpg?s=1024x1024&w=is&k=20&c=TrDK1Bgzmf8UG1IImP9iNZnNAkWZUtDoRyg-ajYPz4g=",
  Name= "Phone Cases",
  Description= "Some quick example text to build on the card title and make up the bulk of the card's content.",
  MoreImages = new List<string>{

    "https://as2.ftcdn.net/v2/jpg/07/33/06/63/1000_F_733066339_dRC7MXf4KeaEnhOW0JUqd6xT1uqJuQCw.jpg",
    "https://t3.ftcdn.net/jpg/05/00/95/02/240_F_500950249_ytHfbqnefLeRTW2remXs3QboPeCZ8o1H.jpg",
    "https://as2.ftcdn.net/v2/jpg/05/16/71/47/1000_F_516714733_xjenmEt1kxdX8aqsBpjLedECfGAH9AN9.jpg",
    "https://as1.ftcdn.net/v2/jpg/07/40/25/46/1000_F_740254601_jUwUqGL9Fzg2NkVx0VPZ8KP2UELJ3LfE.jpg",
    "https://as2.ftcdn.net/v2/jpg/07/47/39/47/1000_F_747394788_5JQO7Hl0O7Yr7zpnJqS45me7GJIaU2Pj.jpg"
  },
    Type= "Regular",
  Color= "Mix",
  Material= " plastic",
  Brand= "Every",
  Price= "$60.00",
  Stock= "170 pieces",
  Desc= " Modern look and quality demo item is a streetwear-inspired collection that continues to break away from the conventions of mainstream fashion. Made in Italy, these black and brown clothing low-top shirts for men."

}
  };



        public List<Product> GetAllProducts() => _products;
    }
}