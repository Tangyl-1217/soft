using System;
using System.Collections.Generic;
using System.Text;

using BWNSUtility;
using BWNSDataset;


namespace BWNSRtTables
{
    public class BWRtTables
    {
        private static int numOfRows = 23;
        private static int numOfRows2 = 25;
        //private static int numOfCols = 7;

        # region tables
        // conversion chart from Wang
        private static double[,] rtTable2 =
        {   // Rt		H12P			H12A			H34P			H34A		    L12P		    L12A            L34P            L34A
            {0.1,       102.1490447,    13.75095304,	101.1229096,    12.84426052,    50.06427262,    6.095571395,    48.62371759,    5.351831245},
            {0.146,     84.23271142,    11.09432361,	83.09699922,    10.22689024,    41.02358295,    4.804205079,    39.48136699,    4.118708190},
            {0.215,     69.07351707,    8.862049120,	67.82417388,    8.039331001,    33.35243044,    3.729778854,    31.72391064,    3.108748218},
            {0.316,	    56.61059364,    7.043384948,	55.24617676,    6.270107452,    27.02657728,    2.86662124,     25.33828984,    2.313939523},
            {0.464,     46.32244181,    5.560159413,	44.84760356,    4.841787688,    21.79315106,    2.176112908,    20.0799179,     1.694474601},
            {0.681,     37.80705409,    4.352570283,	36.23477086,    3.694386889,    17.46018597,    1.628112897,    15.76351395,    1.218405057},
            {1,         30.73528406,    3.371532165,	29.08595643,    2.778428618,    13.8716637,     1.197439213,    12.2367611,     0.858380851},
            {1.467,     24.88211315,    2.582536528,	23.18519841,    2.05820597,     10.92328252,    0.865339727,    9.393818566,    0.592822448},
            {2.154,     20.01518108,    1.950129114,	18.30809835,    1.497032309,    8.505002212,    0.612628904,    7.118499982,    0.400494352},
            {3.162,     15.98617037,    1.450148241,	14.31233596,    1.068447608,    6.545763488,    0.424899097,    5.328285284,    0.265012605},
            {4.641,     12.65962215,    1.060002104,	11.06432212,    0.747387308,    4.976408149,    0.288576184,    3.940479477,    0.171894685},
            {6.812,     9.925598688,    0.760342009,    8.450809975,    0.511986313,    3.735857747,    0.19193031,     2.880698006,    0.109413129},
            {10,        7.695011833,    0.534506343,	6.374214173,    0.343400706,    2.769687265,    0.125104134,    2.083491428,    0.068452563},
            {14.677,    5.895202271,    0.368109413,	4.749392298,    0.225712958,    2.029682046,    0.080079671,    1.492939783,    0.042204566},
            {21.544,    4.459811969,    0.248260649,	3.496368137,    0.145494386,    1.471260772,    0.050407217,    1.060852162,    0.025687401},
            {31.622,    3.331875482,    0.164084319,	2.545402756,    0.092139056,    1.055985511,    0.031252839,    0.748417182,    0.015461166},
            {46.4158,   2.458866558,    0.106407561,	1.834228448,    0.05743651,     0.750840785,    0.01915376,     0.524537403,    0.009231800},
            {68.129,    1.793909986,    0.067836821,	1.309863788,    0.035329248,    0.529342667,    0.011718103,    0.365502656,    0.005517495},
            {100,       1.295042795,    0.042580718,	0.928029261,    0.021482886,    0.370580444,    0.007269345,    0.253486529,    0.003350317},
            {146.779,   0.925695001,    0.026358415,    0.652866266,    0.012935074,    0.258141447,    0.004649832,    0.175213442,    0.002101734},
            {215.443,   0.655419019,    0.016174039,	0.456286589,    0.007747141,    0.179259711,    0.003103689,    0.120858843,    0.001379417},
            {316.227,   0.460042828,    0.009951915,	0.317033507,    0.004664626,    0.124282032,    0.002170571,    0.08327762,     0.000951754},
            {464.158,   0.320578907,    0.006236066,	0.219215815,    0.002866014,    0.086112665,    0.001584941,    0.05735991,     0.000688132},
            {681.292,   0.222147986,    0.004034524,    0.151016917,    0.001821975,    0.059663271,    0.001198696,    0.039508347,    0.000517004},
            {1000,      0.153282442,    0.002713616,    0.103742227,    0.001207416,    0.041344682,    0.000930258,    0.027216724,    0.000399592}
        };

        // conversion chart from Liu
        private static double[,] rtTableH12 = 
        {   // Rt			         A1			             A2			             P1			             P2		                 A2/A1		             P2-P1
            {0.99999995E+03,         0.24496918E-04,         0.12962969E-04,         0.85580892E+02,         0.85476901E+02,         0.55281392E+01,         0.10399098E+00},
            {0.80000002E+03,         0.24496460E-04,         0.12962594E-04,         0.85515947E+02,         0.85382489E+02,         0.55282285E+01,         0.13345782E+00},
            {0.49999998E+03,         0.24494820E-04,         0.12961157E-04,         0.85321190E+02,         0.85099389E+02,         0.55286096E+01,         0.22180153E+00},
            {0.24999999E+03,         0.24486402E-04,         0.12953902E-04,         0.84802929E+02,         0.84346254E+02,         0.55304877E+01,         0.45667544E+00},
            {0.12499999E+03,         0.24453347E-04,         0.12925441E-04,         0.83775334E+02,         0.82854739E+02,         0.55378589E+01,         0.92059494E+00},
            {0.10000000E+03,         0.24429117E-04,         0.12904634E-04,         0.83268260E+02,         0.82120098E+02,         0.55432413E+01,         0.11481621E+01},
            {0.79999999E+02,         0.24392378E-04,         0.12873118E-04,         0.82642625E+02,         0.81215373E+02,         0.55514080E+01,         0.14272521E+01},
            {0.50000001E+02,         0.24246519E-04,         0.12748522E-04,         0.80832355E+02,         0.78611539E+02,         0.55837913E+01,         0.22208156E+01},
            {0.25000001E+02,         0.23724308E-04,         0.12310335E-04,         0.76529650E+02,         0.72537635E+02,         0.56984741E+01,         0.39920155E+01},
            {0.12500000E+02,         0.22629651E-04,         0.11439072E-04,         0.69408800E+02,         0.62808399E+02,         0.59257410E+01,         0.66004013E+01},
            {0.99999999E+01,         0.22107444E-04,         0.11043518E-04,         0.66249768E+02,         0.58563477E+02,         0.60286219E+01,         0.76862903E+01},
            {0.80000000E+01,         0.21475196E-04,         0.10577548E-04,         0.62554845E+02,         0.53630876E+02,         0.61510427E+01,         0.89239688E+01},
            {0.49999999E+01,         0.19721171E-04,         0.93432777E-05,         0.52721212E+02,         0.40643403E+02,         0.64886688E+01,         0.12077810E+02},
            {0.25000000E+01,         0.15995485E-04,         0.69545873E-05,         0.31748034E+02,         0.13395653E+02,         0.72345210E+01,         0.18352381E+02},
            {0.12500000E+01,         0.11146442E-04,         0.42445952E-05,         0.28362545E+00,        -0.26912313E+02,         0.83859997E+01,         0.27195939E+02},
            {0.10000000E+01,         0.94922897E-05,         0.34195458E-05,        -0.12707991E+02,        -0.43438284E+02,         0.88680513E+01,         0.30730294E+02},
            {0.76923080E+00,         0.75933936E-05,         0.25387463E-05,        -0.30129393E+02,        -0.65523606E+02,         0.95163323E+01,         0.35394213E+02},
            {0.62499999E+00,         0.61759344E-05,         0.19311372E-05,        -0.45759418E+02,        -0.85289576E+02,         0.10097791E+02,         0.39530158E+02},
            {0.50000000E+00,         0.47824044E-05,         0.13794926E-05,        -0.64579901E+02,        -0.10905698E+03,         0.10798538E+02,         0.44477077E+02},
            {0.33333333E+00,         0.27082336E-05,         0.65688598E-06,        -0.10488276E+03,        -0.15987762E+03,         0.12303923E+02,         0.54994861E+02},
            {0.25000000E+00,         0.16436282E-05,         0.34412099E-06,        -0.13897918E+03,        -0.20286731E+03,         0.13581849E+02,         0.63888124E+02},
            {0.20000000E+00,         0.10464067E-05,         0.19215547E-06,        -0.16901172E+03,        -0.24077189E+03,         0.14720955E+02,         0.71760166E+02},
            {0.10000000E+00,         0.16698512E-06,         0.18188311E-07,         0.73394417E+02,        -0.28781523E+02,         0.19257708E+02,         0.10217594E+03}
        };
        private static double[,] rtTableH34 = 
        {
            {0.99999995E+03,         0.10740057E-03,         0.40506242E-04,         0.85703913E+02,         0.85637620E+02,         0.84696929E+01,         0.66292842E-01},
            {0.80000002E+03,         0.10739980E-03,         0.40505695E-04,         0.85678044E+02,         0.85589781E+02,         0.84697477E+01,         0.88263030E-01},
            {0.49999998E+03,         0.10739790E-03,         0.40503934E-04,         0.85600453E+02,         0.85446313E+02,         0.84699718E+01,         0.15414034E+00},
            {0.24999999E+03,         0.10738721E-03,         0.40494663E-04,         0.85393847E+02,         0.85064446E+02,         0.84710950E+01,         0.32940041E+00},
            {0.12499999E+03,         0.10734535E-03,         0.40458292E-04,         0.84983084E+02,         0.84306559E+02,         0.84755136E+01,         0.67652507E+00},
            {0.10000000E+03,         0.10731429E-03,         0.40431538E-04,         0.84779550E+02,         0.83932020E+02,         0.84787462E+01,         0.84753004E+00},
            {0.79999999E+02,         0.10726726E-03,         0.40390967E-04,         0.84527388E+02,         0.83469222E+02,         0.84836589E+01,         0.10581666E+01},
            {0.50000001E+02,         0.10707874E-03,         0.40229367E-04,         0.83789239E+02,         0.82124474E+02,         0.85032007E+01,         0.16647649E+01},
            {0.25000001E+02,         0.10637791E-03,         0.39642802E-04,         0.81966328E+02,         0.78882729E+02,         0.85737422E+01,         0.30835991E+01},
            {0.12500000E+02,         0.10475468E-03,         0.38366106E-04,         0.78753255E+02,         0.73389756E+02,         0.87245142E+01,         0.53634983E+01},
            {0.99999999E+01,         0.10391033E-03,         0.37736303E-04,         0.77276833E+02,         0.70921975E+02,         0.87979877E+01,         0.63548577E+01},
            {0.80000000E+01,         0.10283730E-03,         0.36959437E-04,         0.75520823E+02,         0.68019331E+02,         0.88885064E+01,         0.75014921E+01},
            {0.49999999E+01,         0.99597646E-04,         0.34733881E-04,         0.70714261E+02,         0.60222085E+02,         0.91499153E+01,         0.10492176E+02},
            {0.25000000E+01,         0.91449798E-04,         0.29692910E-04,         0.59994314E+02,         0.43350890E+02,         0.97705997E+01,         0.16643424E+02},
            {0.12500000E+01,         0.77908222E-04,         0.22488171E-04,         0.43195437E+02,         0.17701889E+02,         0.10792583E+02,         0.25493548E+02},
            {0.10000000E+01,         0.72299037E-04,         0.19837226E-04,         0.36100177E+02,         0.70394537E+01,         0.11233031E+02,         0.29060723E+02},
            {0.76923080E+00,         0.65000167E-04,         0.16642151E-04,         0.26489662E+02,        -0.73014361E+01,         0.11834100E+02,         0.33791098E+02},
            {0.62499999E+00,         0.58773739E-04,         0.14129142E-04,         0.17801415E+02,        -0.20195271E+02,         0.12381350E+02,         0.37996686E+02},
            {0.50000000E+00,         0.51770296E-04,         0.11524818E-04,         0.72813048E+01,        -0.35743053E+02,         0.13048931E+02,         0.43024357E+02},
            {0.33333333E+00,         0.38787662E-04,         0.73024032E-05,        -0.15390944E+02,        -0.69086352E+02,         0.14504556E+02,         0.53695408E+02},
            {0.25000000E+00,         0.29946803E-04,         0.48796214E-05,        -0.34667354E+02,        -0.97313880E+02,         0.15759287E+02,         0.62646526E+02},
            {0.20000000E+00,         0.23634404E-04,         0.33855684E-05,        -0.51715705E+02,        -0.12219470E+03,         0.16878261E+02,         0.70478992E+02},
            {0.10000000E+00,         0.88190883E-05,         0.75869582E-06,        -0.11882610E+03,        -0.21982457E+03,         0.21307120E+02,         0.10099848E+03}
        };
        private static double[,] rtTableL12 = 
        {
            {0.99999995E+03,         0.61264844E-05,         0.32412750E-05,         0.88895075E+02,         0.88869129E+02,         0.55299091E+01,         0.25945944E-01},
            {0.80000002E+03,         0.61264875E-05,         0.32412748E-05,         0.88878854E+02,         0.88845551E+02,         0.55299140E+01,         0.33303019E-01},
            {0.49999998E+03,         0.61264575E-05,         0.32412499E-05,         0.88830193E+02,         0.88774819E+02,         0.55299383E+01,         0.55373513E-01},
            {0.24999999E+03,         0.61263178E-05,         0.32411321E-05,         0.88700447E+02,         0.88586230E+02,         0.55300559E+01,         0.11421696E+00},
            {0.12499999E+03,         0.61257990E-05,         0.32406825E-05,         0.88441099E+02,         0.88209288E+02,         0.55305253E+01,         0.23181029E+00},
            {0.10000000E+03,         0.61253941E-05,         0.32403368E-05,         0.88311536E+02,         0.88021003E+02,         0.55308775E+01,         0.29053387E+00},
            {0.79999999E+02,         0.61247824E-05,         0.32398083E-05,         0.88149730E+02,         0.87785886E+02,         0.55314271E+01,         0.36384334E+00},
            {0.50000001E+02,         0.61221258E-05,         0.32375210E-05,         0.87665649E+02,         0.87082749E+02,         0.55337930E+01,         0.58289922E+00},
            {0.25000001E+02,         0.61093626E-05,         0.32265686E-05,         0.86390867E+02,         0.85234320E+02,         0.55450998E+01,         0.11565468E+01},
            {0.12500000E+02,         0.60637975E-05,         0.31876484E-05,         0.83957537E+02,         0.81729779E+02,         0.55854855E+01,         0.22277585E+01},
            {0.99999999E+01,         0.60341418E-05,         0.31625003E-05,         0.82813062E+02,         0.80097146E+02,         0.56116986E+01,         0.27159160E+01},
            {0.80000000E+01,         0.59934973E-05,         0.31282912E-05,         0.81450777E+02,         0.78169635E+02,         0.56474626E+01,         0.32811416E+01},
            {0.49999999E+01,         0.58636224E-05,         0.30212603E-05,         0.77738888E+02,         0.73006023E+02,         0.57595569E+01,         0.47328649E+01},
            {0.25000000E+01,         0.55291866E-05,         0.27617320E-05,         0.69379704E+02,         0.61687126E+02,         0.60295944E+01,         0.76925770E+01},
            {0.12500000E+01,         0.49323539E-05,         0.23365912E-05,         0.55854041E+02,         0.43769751E+02,         0.64894299E+01,         0.12084290E+02},
            {0.10000000E+01,         0.46697396E-05,         0.21607973E-05,         0.50047839E+02,         0.36178412E+02,         0.66935729E+01,         0.13869427E+02},
            {0.76923080E+00,         0.43150666E-05,         0.19329115E-05,         0.42114202E+02,         0.25870161E+02,         0.69755106E+01,         0.16244041E+02},
            {0.62499999E+00,         0.40004357E-05,         0.17392076E-05,         0.34884903E+02,         0.16525758E+02,         0.72351176E+01,         0.18359145E+02},
            {0.50000000E+00,         0.36325758E-05,         0.15222353E-05,         0.26071863E+02,         0.51840231E+01,         0.75546581E+01,         0.20887840E+02},
            {0.33333333E+00,         0.29069661E-05,         0.11233916E-05,         0.68972103E+01,        -0.19351443E+02,         0.82581757E+01,         0.26248653E+02},
            {0.25000000E+00,         0.23737996E-05,         0.85510148E-06,        -0.95633384E+01,        -0.40300634E+02,         0.88685279E+01,         0.30737295E+02},
            {0.20000000E+00,         0.19683280E-05,         0.66588439E-06,        -0.24219483E+02,        -0.58885618E+02,         0.94139727E+01,         0.34666135E+02},
            {0.10000000E+00,         0.89026028E-06,         0.23448725E-06,        -0.82561853E+02,        -0.13257136E+03,         0.11587955E+02,         0.50009506E+02}        
        };
        private static double[,] rtTableL34 = 
        {
            {0.99999995E+03,         0.26867473E-04,         0.10131505E-04,         0.88925772E+02,         0.88909229E+02,         0.84710572E+01,         0.16542828E-01},
            {0.80000002E+03,         0.26867500E-04,         0.10131514E-04,         0.88919309E+02,         0.88897279E+02,         0.84710584E+01,         0.22029406E-01},
            {0.49999998E+03,         0.26867454E-04,         0.10131479E-04,         0.88899921E+02,         0.88861432E+02,         0.84710733E+01,         0.38488597E-01},
            {0.24999999E+03,         0.26867261E-04,         0.10131323E-04,         0.88848223E+02,         0.88765850E+02,         0.84711443E+01,         0.82373375E-01},
            {0.12499999E+03,         0.26866626E-04,         0.10130757E-04,         0.88744868E+02,         0.88574780E+02,         0.84714245E+01,         0.17008846E+00},
            {0.10000000E+03,         0.26866076E-04,         0.10130303E-04,         0.88693222E+02,         0.88479318E+02,         0.84716363E+01,         0.21390325E+00},
            {0.79999999E+02,         0.26865325E-04,         0.10129634E-04,         0.88628703E+02,         0.88360087E+02,         0.84719670E+01,         0.26861638E+00},
            {0.50000001E+02,         0.26861963E-04,         0.10126708E-04,         0.88435516E+02,         0.88003270E+02,         0.84733889E+01,         0.43224636E+00},
            {0.25000001E+02,         0.26845608E-04,         0.10112618E-04,         0.87924780E+02,         0.87062310E+02,         0.84801926E+01,         0.86246991E+00},
            {0.12500000E+02,         0.26786665E-04,         0.10062121E-04,         0.86935301E+02,         0.85256545E+02,         0.85045821E+01,         0.16787560E+01},
            {0.99999999E+01,         0.26747691E-04,         0.10029073E-04,         0.86460475E+02,         0.84400966E+02,         0.85205101E+01,         0.20595084E+01},
            {0.80000000E+01,         0.26693426E-04,         0.99835143E-05,         0.85885895E+02,         0.83376312E+02,         0.85424173E+01,         0.25095830E+01},
            {0.49999999E+01,         0.26512770E-04,         0.98356915E-05,         0.84268158E+02,         0.80549819E+02,         0.86130040E+01,         0.37183394E+01},
            {0.25000000E+01,         0.25993725E-04,         0.94387775E-05,         0.80425448E+02,         0.74058085E+02,         0.87990554E+01,         0.63673630E+01},
            {0.12500000E+01,         0.24914242E-04,         0.86876597E-05,         0.73864953E+02,         0.63360962E+02,         0.91508976E+01,         0.10503992E+02},
            {0.10000000E+01,         0.24383626E-04,         0.83428217E-05,         0.70951243E+02,         0.58717174E+02,         0.93157066E+01,         0.12234069E+02},
            {0.76923080E+00,         0.23612716E-04,         0.78639004E-05,         0.66899226E+02,         0.52336391E+02,         0.95501590E+01,         0.14562835E+02},
            {0.62499999E+00,         0.22875100E-04,         0.74265393E-05,         0.63148126E+02,         0.46493705E+02,         0.97715306E+01,         0.16654421E+02},
            {0.50000000E+00,         0.21944693E-04,         0.69000820E-05,         0.58511864E+02,         0.39341209E+02,         0.10049505E+02,         0.19170655E+02},
            {0.33333333E+00,         0.19864691E-04,         0.58105768E-05,         0.48236190E+02,         0.23692984E+02,         0.10677252E+02,         0.24543206E+02},
            {0.25000000E+00,         0.18083128E-04,         0.49610635E-05,         0.39260073E+02,         0.10189809E+02,         0.11233975E+02,         0.29070264E+02},
            {0.20000000E+00,         0.16540910E-04,         0.42815992E-05,         0.31181429E+02,        -0.18719191E+01,         0.11739068E+02,         0.33053348E+02},
            {0.10000000E+00,         0.11156212E-04,         0.22753299E-05,        -0.14222203E+01,        -0.50064162E+02,         0.13809448E+02,         0.48641942E+02}
        };
        # endregion

        private static BWCubicSpline rt2paSplineH12P;
        private static BWCubicSpline rt2paSplineH12A;
        private static BWCubicSpline rt2paSplineH34P;
        private static BWCubicSpline rt2paSplineH34A;
        private static BWCubicSpline rt2paSplineL12P;
        private static BWCubicSpline rt2paSplineL12A;
        private static BWCubicSpline rt2paSplineL34P;
        private static BWCubicSpline rt2paSplineL34A;

        private static BWCubicSpline pa2rtSplineH12P;
        private static BWCubicSpline pa2rtSplineH12A;
        private static BWCubicSpline pa2rtSplineH34P;
        private static BWCubicSpline pa2rtSplineH34A;
        private static BWCubicSpline pa2rtSplineL12P;
        private static BWCubicSpline pa2rtSplineL12A;
        private static BWCubicSpline pa2rtSplineL34P;
        private static BWCubicSpline pa2rtSplineL34A;

        private static bool initialised = false;

        // not useful
        public static double[] AirHang8
        {
            get
            {
                double[] airHang8 = new double[8];
                for (int j = 0; j < 8; j++) airHang8[j] = rtTable2[numOfRows2 - 1, j + 1];
                return airHang8;
            }
        }

        // modified by sw on 5/2/2011
        // all entries in the table are subtracted by corresponding minimum values
        private static void initializeRtTables()
        {
            int n = numOfRows;
            double[] xIn = new double[n];
            double[] yIn = new double[n];

            int colP = 6;
            int colA = 5;

            // rtSplineH12P
            rt2paSplineH12P = new BWCubicSpline();
            pa2rtSplineH12P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableH12[n - 1 - i, 0];
                yIn[i] = rtTableH12[n - 1 - i, colP] - rtTableH12[0, colP];
            }
            rt2paSplineH12P.SetData(n, xIn, yIn);
            pa2rtSplineH12P.SetData(n, yIn, xIn);
            // rtSplineH12A
            rt2paSplineH12A = new BWCubicSpline();
            pa2rtSplineH12A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableH12[n - 1 - i, 0];
                yIn[i] = rtTableH12[n - 1 - i, colA] - rtTableH12[0, colA];
            }
            rt2paSplineH12A.SetData(n, xIn, yIn);
            pa2rtSplineH12A.SetData(n, yIn, xIn);

            // rtSplineH34P
            rt2paSplineH34P = new BWCubicSpline();
            pa2rtSplineH34P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableH34[n - 1 - i, 0];
                yIn[i] = rtTableH34[n - 1 - i, colP] - rtTableH34[0, colP];
            }
            rt2paSplineH34P.SetData(n, xIn, yIn);
            pa2rtSplineH34P.SetData(n, yIn, xIn);
            // rtSplineH34A
            rt2paSplineH34A = new BWCubicSpline();
            pa2rtSplineH34A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableH34[n - 1 - i, 0];
                yIn[i] = rtTableH34[n - 1 - i, colA] - rtTableH34[0, colA];
            }
            rt2paSplineH34A.SetData(n, xIn, yIn);
            pa2rtSplineH34A.SetData(n, yIn, xIn);

            // rtSplineL12P
            rt2paSplineL12P = new BWCubicSpline();
            pa2rtSplineL12P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableL12[n - 1 - i, 0];
                yIn[i] = rtTableL12[n - 1 - i, colP] - rtTableL12[0, colP];
            }
            rt2paSplineL12P.SetData(n, xIn, yIn);
            pa2rtSplineL12P.SetData(n, yIn, xIn);
            // rtSplineL12A
            rt2paSplineL12A = new BWCubicSpline();
            pa2rtSplineL12A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableL12[n - 1 - i, 0];
                yIn[i] = rtTableL12[n - 1 - i, colA] - rtTableL12[0, colA];
            }
            rt2paSplineL12A.SetData(n, xIn, yIn);
            pa2rtSplineL12A.SetData(n, yIn, xIn);

            // rtSplineL34P
            rt2paSplineL34P = new BWCubicSpline();
            pa2rtSplineL34P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableL34[n - 1 - i, 0];
                yIn[i] = rtTableL34[n - 1 - i, colP] - rtTableL34[0, colP];
            }
            rt2paSplineL34P.SetData(n, xIn, yIn);
            pa2rtSplineL34P.SetData(n, yIn, xIn);
            // rtSplineL34A
            rt2paSplineL34A = new BWCubicSpline();
            pa2rtSplineL34A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTableL34[n - 1 - i, 0];
                yIn[i] = rtTableL34[n - 1 - i, colA] - rtTableL34[0, colA];
            }
            rt2paSplineL34A.SetData(n, xIn, yIn);
            pa2rtSplineL34A.SetData(n, yIn, xIn);

            initialised = true;
        }

        private static void initializeRtTables2()
        {
            int n = numOfRows2;
            double[] xIn = new double[n];
            double[] yIn = new double[n];

            // rtSplineH12P
            rt2paSplineH12P = new BWCubicSpline();
            pa2rtSplineH12P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.H12P) + 1];
            }
            rt2paSplineH12P.SetData(n, xIn, yIn);
            pa2rtSplineH12P.SetData(n, yIn, xIn);
            // rtSplineH12A
            rt2paSplineH12A = new BWCubicSpline();
            pa2rtSplineH12A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.H12A) + 1];
            }
            rt2paSplineH12A.SetData(n, xIn, yIn);
            pa2rtSplineH12A.SetData(n, yIn, xIn);

            // rtSplineH34P
            rt2paSplineH34P = new BWCubicSpline();
            pa2rtSplineH34P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.H34P) + 1];
            }
            rt2paSplineH34P.SetData(n, xIn, yIn);
            pa2rtSplineH34P.SetData(n, yIn, xIn);
            // rtSplineH34A
            rt2paSplineH34A = new BWCubicSpline();
            pa2rtSplineH34A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.H34A) + 1];
            }
            rt2paSplineH34A.SetData(n, xIn, yIn);
            pa2rtSplineH34A.SetData(n, yIn, xIn);

            // rtSplineL12P
            rt2paSplineL12P = new BWCubicSpline();
            pa2rtSplineL12P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.L12P) + 1];
            }
            rt2paSplineL12P.SetData(n, xIn, yIn);
            pa2rtSplineL12P.SetData(n, yIn, xIn);
            // rtSplineL12A
            rt2paSplineL12A = new BWCubicSpline();
            pa2rtSplineL12A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.L12A) + 1];
            }
            rt2paSplineL12A.SetData(n, xIn, yIn);
            pa2rtSplineL12A.SetData(n, yIn, xIn);

            // rtSplineL34P
            rt2paSplineL34P = new BWCubicSpline();
            pa2rtSplineL34P = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.L34P) + 1];
            }
            rt2paSplineL34P.SetData(n, xIn, yIn);
            pa2rtSplineL34P.SetData(n, yIn, xIn);
            // rtSplineL34A
            rt2paSplineL34A = new BWCubicSpline();
            pa2rtSplineL34A = new BWCubicSpline();
            for (int i = 0; i < n; i++)
            {
                xIn[i] = rtTable2[i, 0];
                yIn[i] = rtTable2[i, (int)(BWEnumResCurves.L34A) + 1];
            }
            rt2paSplineL34A.SetData(n, xIn, yIn);
            pa2rtSplineL34A.SetData(n, yIn, xIn);

            initialised = true;
        }

        public static double GetPAValue(double rt, BWEnumResCurves curve)
        {
            if (initialised == false) initializeRtTables2();

            switch (curve)
            {
                case BWEnumResCurves.H12P: return rt2paSplineH12P.GetValue(rt);
                case BWEnumResCurves.H12A: return rt2paSplineH12A.GetValue(rt);
                case BWEnumResCurves.H34P: return rt2paSplineH34P.GetValue(rt);
                case BWEnumResCurves.H34A: return rt2paSplineH34A.GetValue(rt);
                case BWEnumResCurves.L12P: return rt2paSplineL12P.GetValue(rt);
                case BWEnumResCurves.L12A: return rt2paSplineL12A.GetValue(rt);
                case BWEnumResCurves.L34P: return rt2paSplineL34P.GetValue(rt);
                case BWEnumResCurves.L34A: return rt2paSplineL34A.GetValue(rt);
                default: return BWDataset.NO_READING;
            }
        }
        public static double GetRtValue(double pa, BWEnumResCurves curve)
        {
            if (initialised == false) initializeRtTables2();

            if (pa < -1)
            {
                if (curve == BWEnumResCurves.H12P ||
                    curve == BWEnumResCurves.H34P ||
                    curve == BWEnumResCurves.L12P ||
                    curve == BWEnumResCurves.L34P)
                {
                    //pa += 180;
                }
            }
            //else if (pa < 0)
            //{
            //    return 1000;
            //}

            switch (curve)
            {
                case BWEnumResCurves.H12P: return pa2rtSplineH12P.GetValue(pa);
                case BWEnumResCurves.H12A: return pa2rtSplineH12A.GetValue(pa);
                case BWEnumResCurves.H34P: return pa2rtSplineH34P.GetValue(pa);
                case BWEnumResCurves.H34A: return pa2rtSplineH34A.GetValue(pa);
                case BWEnumResCurves.L12P: return pa2rtSplineL12P.GetValue(pa);
                case BWEnumResCurves.L12A: return pa2rtSplineL12A.GetValue(pa);
                case BWEnumResCurves.L34P: return pa2rtSplineL34P.GetValue(pa);
                case BWEnumResCurves.L34A: return pa2rtSplineL34A.GetValue(pa);
                default: return BWDataset.NO_READING;
            }
        }
        public static double GetRtValue_Newton(double pa, BWEnumResCurves curve)
        {
            if (initialised == false) initializeRtTables2();

            BWCubicSpline cubicSpline = null;
            switch (curve)
            {
                case BWEnumResCurves.H12P: cubicSpline = rt2paSplineH12P; break;
                case BWEnumResCurves.H12A: cubicSpline = rt2paSplineH12A; break;
                case BWEnumResCurves.H34P: cubicSpline = rt2paSplineH34P; break;
                case BWEnumResCurves.H34A: cubicSpline = rt2paSplineH34A; break;
                case BWEnumResCurves.L12P: cubicSpline = rt2paSplineL12P; break;
                case BWEnumResCurves.L12A: cubicSpline = rt2paSplineL12A; break;
                case BWEnumResCurves.L34P: cubicSpline = rt2paSplineL34P; break;
                case BWEnumResCurves.L34A: cubicSpline = rt2paSplineL34A; break;
                default: break;
            }

            if (cubicSpline == null) return BWDataset.NO_READING;

            // find a rt, such that cubicSpline(rt) = pa;
            double xold = 0;
            double yold = 0;
            double ypold = 0;
            double x = 0.001;
            double y = 0;

            int maxCount = 20;
            int count = 0;
            while (count < maxCount)
            {
                xold = x;
                yold = cubicSpline.GetValue(xold);
                ypold = cubicSpline.GetDerivative(xold);

                if (yold < pa) break;   // pa is too big, returns 0.001
                if (Math.Abs(ypold) < 1.0e-8) break;

                x = xold - (yold - pa) / (ypold);
                y = cubicSpline.GetValue(x);

                if (Math.Abs(x - xold) < 0.001 || Math.Abs(y - pa) < 0.00001) break;

                count++;
            }

            // limit rt in [0.01, 2000]
            //double rt = Newton(cubicSpline, pa, 0.001);
            double rt = x;
            if (rt < 0.01) rt = 0.01;
            else if (rt > 2000) rt = 2000;

            return rt;
        }

        public static double Newton(BWCubicSpline cubicSpline, double yT, double x0)
        {
            if (cubicSpline == null) return BWDataset.NO_READING;

            // find a xT, such that cubicSpline(xT) = yT;
            int MaxCount = 20;
            double EPS_x = 1.0e-3;
            double EPS_y = 1.0e-5;
            double EPS_yp = 1.0e-8;

            double xold = 0;
            double yold = 0;
            double ypold = 0;
            double x = x0;
            double y = 0;

            int count = 0;
            while (count < MaxCount)
            {
                xold = x;
                yold = cubicSpline.GetValue(xold);
                ypold = cubicSpline.GetDerivative(xold);

                if (yold < yT) break;   // yT is too big, returns xold
                if (Math.Abs(ypold) < EPS_yp) break;

                x = xold - (yold - yT) / (ypold);
                y = cubicSpline.GetValue(x);

                if (Math.Abs(x - xold) < EPS_x || Math.Abs(y - yT) < EPS_y) break;

                count++;
            }

            return x;
        }

        public static void Test()
        {
            //// test L12A
            //int col = 1;
            //int m = 0;

            //int k = 500;
            //double max = rtTable2[0, col];
            //double min = rtTable2[numOfRows2 - 1, col];
            //double step = (max - min) / k;
            //for (int i = 0; i < k; i++)
            //{
            //    double pa = min + (max-min)*i/k;
            //    double rt = BWNSRtTables.BWRtTables.GetRtValue(pa-min, (BWEnumResCurves)(m));

            //    System.Diagnostics.Debug.WriteLine(String.Format("{0} {1}", pa, rt));
            //}

            // test rt -> pa
            for (int j = 0; j < 8; j++)
            {
                BWEnumResCurves curve = (BWEnumResCurves)j;
                System.Diagnostics.Debug.WriteLine(String.Format("Curve {0}", curve));
                int n = 3;
                for (int i = 1; i < numOfRows2; i++)
                {
                    double rt1 = rtTable2[i-1, 0];
                    double rt2 = rtTable2[i, 0];
                    if (i == numOfRows2 - 1) n = 4;
                    for (int s = 0; s < n; s++)
                    {
                        double rt = rt1 + (rt2 - rt1) * s / 3;
                        double pa = BWRtTables.GetPAValue(rt, curve);
                        System.Diagnostics.Debug.WriteLine(String.Format("{0} {1}", rt, pa));
                    }
                }
            }

            // test pa -> rt
            for (int j = 0; j < 8; j++)
            {
                BWEnumResCurves curve = (BWEnumResCurves)j;
                System.Diagnostics.Debug.WriteLine(String.Format("Curve {0}", curve));
                int n = 3;
                for (int i = 1; i < numOfRows2; i++)
                {
                    double pa1 = rtTable2[i - 1, j+1];
                    double pa2 = rtTable2[i, j + 1];
                    if (i == numOfRows2 - 1) n = 4;
                    for (int s = 0; s < n; s++)
                    {
                        double pa = pa1 + (pa2 - pa1) * s / 3;
                        double rt = BWRtTables.GetRtValue(pa, curve);
                        System.Diagnostics.Debug.WriteLine(String.Format("{0} {1}", pa, rt));
                    }
                }
            }
        }
    }

    public struct BWBoreholeCorrectionSpline
    {
        public int BoreholeSizeIndex;
        public BWEnumResCurves Curve;
        public int BoreholeMudResIndex;
        public bool EnableDielectricConstantCorrection;
        public BWCubicSpline Spline;
    }

    public class BWBoreholeCorrection
    {
        // steps of correction:
        // 1. given bhSize, sfTemp, sfMudRes, locating bhSize indices;
        // 2. create borehole correction object;
        // 3. calculate bhMudRes by given Temp - use a formula, locating bhMudRes indices;
        // 4. get/create splines at located bhSize and bhMudRes indices;
        // 5. get Rcor at each index, do linear interpolation twice (mud index first and bhSize index afterward)
        private static int numOfRows = 25;      // number of Rt = Rcor
        private static int numOfCols = 25;      // number of mud resistivity
        # region tables without epsilon correction
        // holesize = 8-1/2", 25 x 25 table
        private static double[,] bc0TableH12P = {   // without epsilon correction
            {102.1216958,	102.1315852,	102.1390337,	102.1445256,	102.1484314,	102.1511629,	102.1530796,	102.1543903,	102.1552967,	102.1559203,	102.1563454,	102.1566356,	102.1568338,	102.1569689,	102.157061,	102.1571238,	102.1571666,	102.1571958,	102.1572157,	102.1572292,	102.1572385,	102.1572447,	102.157249,	102.1572519,	102.1572539},
            {84.19862368,	84.2102365,	84.21875345,	84.22492179,	84.22925661,	84.23226428,	84.23436349,	84.23579395,	84.23678083,	84.23745858,	84.23792023,	84.23823499,	84.23845,	84.23859637,	84.23869622,	84.2387643,	84.23881068,	84.23884228,	84.23886382,	84.23887849,	84.23888848,	84.2388953,	84.23889994,	84.2389031,	84.23890525},
            {69.03385817,	69.04687844,	69.05627431,	69.06300194,	69.06769276,	69.07093013,	69.0731815,	69.07471188,	69.07576593,	69.076489,	69.07698113,	69.0773165,	69.0775455,	69.07770136,	69.07780767,	69.07788014,	69.07792951,	69.07796315,	69.07798607,	69.07800168,	69.07801232,	69.07801957,	69.07802451,	69.07802788,	69.07803017},
            {56.56652647,	56.58066894,	56.59077057,	56.59794975,	56.60292916,	56.60635332,	56.60872869,	56.61034062,	56.61144956,	56.61220969,	56.61272676,	56.61307899,	56.61331945,	56.61348308,	56.61359468,	56.61367075,	56.61372257,	56.61375787,	56.61378193,	56.61379831,	56.61380948,	56.61381709,	56.61382227,	56.6138258,	56.61382821},
            {46.27491846,	46.28995574,	46.30062308,	46.30816564,	46.31337802,	46.31695329,	46.31942915,	46.32110725,	46.32226076,	46.32305099,	46.32358833,	46.32395428,	46.32420406,	46.32437401,	46.32448991,	46.3245689,	46.32462272,	46.32465937,	46.32468435,	46.32470137,	46.32471296,	46.32472086,	46.32472625,	46.32472991,	46.32473241},
            {37.75683961,	37.77258686,	37.78370562,	37.79153945,	37.7969392,	37.80063632,	37.80319336,	37.80492499,	37.80611459,	37.80692921,	37.80748299,	37.80786006,	37.8081174,	37.80829248,	37.80841186,	37.80849323,	37.80854866,	37.80858642,	37.80861215,	37.80862967,	37.80864162,	37.80864975,	37.8086553,	37.80865907,	37.80866165},
            {30.68292329,	30.69924912,	30.71073957,	30.71881525,	30.72437162,	30.72817112,	30.73079662,	30.73257351,	30.73379369,	30.73462901,	30.73519675,	30.73558327,	30.73584703,	30.73602647,	30.73614882,	30.73623221,	30.73628902,	30.73632771,	30.73635408,	30.73637204,	30.73638428,	30.73639261,	30.73639829,	30.73640216,	30.7364048},
            {24.82795643,	24.84477875,	24.85659305,	24.86488213,	24.8705781,	24.87446955,	24.87715689,	24.87897484,	24.88022284,	24.88107702,	24.8816575,	24.88205265,	24.88232229,	24.88250572,	24.88263079,	24.88271602,	24.88277409,	24.88281364,	24.88284059,	24.88285895,	24.88287146,	24.88287998,	24.88288579,	24.88288974,	24.88289244},
            {19.95941136,	19.97669187,	19.98881003,	19.99730211,	20.00313233,	20.00711294,	20.0098606,	20.01171877,	20.01299411,	20.01386687,	20.01445991,	20.01486359,	20.01513903,	20.0153264,	20.01545415,	20.01554122,	20.01560053,	20.01564093,	20.01566846,	20.01568721,	20.01569998,	20.01570869,	20.01571462,	20.01571866,	20.01572141},
            {15.92887291,	15.94659903,	15.95901652,	15.96771078,	15.97367588,	15.97774664,	15.9805556,	15.98245477,	15.98375804,	15.98464982,	15.98525573,	15.98566816,	15.98594956,	15.98614097,	15.98627148,	15.98636043,	15.98642101,	15.98646228,	15.98649041,	15.98650956,	15.98652261,	15.98653151,	15.98653756,	15.98654169,	15.9865445},
            {12.60083403,	12.61900527,	12.63172391,	12.64062291,	12.64672529,	12.65088819,	12.65375996,	12.65570124,	12.65703324,	12.6579446,	12.65856378,	12.65898521,	12.65927275,	12.65946834,	12.65960169,	12.65969258,	12.65975448,	12.65979665,	12.65982539,	12.65984496,	12.6598583,	12.65986738,	12.65987357,	12.65987779,	12.65988066},
            {9.86535185,	9.883967575,	9.896987483,	9.90609177,	9.912332117,	9.916587752,	9.919522831,	9.921506599,	9.922867601,	9.923798732,	9.924431313,	9.924861855,	9.925155601,	9.925355406,	9.925491635,	9.925584475,	9.925647717,	9.925690791,	9.925720146,	9.92574014,	9.925753764,	9.925763045,	9.925769369,	9.925773677,	9.925776612},
            {7.633363809,	7.65241407,	7.665727887,	7.675032306,	7.681407125,	7.685753158,	7.688749954,	7.690775141,	7.69216442,	7.693114832,	7.69376048,	7.694199902,	7.6944997,	7.694703619,	7.69484265,	7.694937401,	7.695001943,	7.695045903,	7.695075861,	7.695096266,	7.69511017,	7.695119642,	7.695126096,	7.695130492,	7.695133488},
            {5.832253353,	5.85171349,	5.865303207,	5.874794962,	5.881295431,	5.885725838,	5.888780196,	5.890843993,	5.892259624,	5.893227999,	5.893885821,	5.894333514,	5.894638949,	5.894846699,	5.894988341,	5.89508487,	5.895150623,	5.895195408,	5.895225928,	5.895246716,	5.895260881,	5.895270531,	5.895277106,	5.895281585,	5.895284636},
            {4.395703101,	4.415534151,	4.429371897,	4.439031336,	4.445643948,	4.45014951,	4.453255072,	4.455353185,	4.456792221,	4.457776544,	4.458445171,	4.458900205,	4.459210642,	4.45942179,	4.459565748,	4.459663855,	4.459730683,	4.459776199,	4.459807218,	4.459828345,	4.459842742,	4.459852549,	4.459859231,	4.459863783,	4.459866885},
            {3.266778053,	3.286929764,	3.300980251,	3.310782737,	3.317490654,	3.322059922,	3.325208809,	3.327335921,	3.32879472,	3.329792502,	3.330470243,	3.330931466,	3.33124612,	3.331460134,	3.331606045,	3.331705481,	3.331773215,	3.331819348,	3.331850787,	3.3318722,	3.331886792,	3.331896732,	3.331903504,	3.331908118,	3.331911262},
            {2.392963576,	2.413380328,	2.427605098,	2.437524031,	2.444309183,	2.448929915,	2.452113725,	2.454264176,	2.455738864,	2.456747459,	2.457432518,	2.457898711,	2.458216749,	2.458433062,	2.458580539,	2.458681043,	2.458749503,	2.458796131,	2.458827907,	2.45884955,	2.458864298,	2.458874345,	2.458881189,	2.458885853,	2.45888903},
            {1.727377939,	1.74800466,	1.762366167,	1.772375816,	1.779220827,	1.783881299,	1.787092009,	1.789260405,	1.790747294,	1.791764184,	1.792454856,	1.792924857,	1.793245488,	1.793463563,	1.79361224,	1.793713561,	1.793782577,	1.793829584,	1.793861618,	1.793883438,	1.793898305,	1.793908434,	1.793915334,	1.793920035,	1.793923238},
            {1.228037108,	1.248824254,	1.263289159,	1.273366875,	1.280256545,	1.284946544,	1.288177181,	1.290358844,	1.291854741,	1.29287775,	1.293572558,	1.294045365,	1.294367906,	1.294587278,	1.294736838,	1.294838761,	1.294908187,	1.294955473,	1.294987697,	1.295009645,	1.295024601,	1.29503479,	1.295041731,	1.29504646,	1.295049682},
            {0.85834408,	0.879249977,	0.893790566,	0.903917677,	0.910839545,	0.915550734,	0.918795623,	0.920986752,	0.922489065,	0.923516427,	0.924214176,	0.924688977,	0.925012875,	0.925233168,	0.925383356,	0.925485705,	0.925555422,	0.925602905,	0.925635265,	0.925657305,	0.925672323,	0.925682554,	0.925689525,	0.925694274,	0.925697509},
            {0.587824715,	0.608815758,	0.623409933,	0.63357167,	0.64051594,	0.645241788,	0.648496498,	0.65069413,	0.652200843,	0.653231186,	0.653930947,	0.65440711,	0.654731935,	0.654952857,	0.655103473,	0.655206115,	0.65527603,	0.655323649,	0.6553561,	0.655378203,	0.655393264,	0.655403524,	0.655410514,	0.655415277,	0.655418521},
            {0.39228258,	0.413332769,	0.427963645,	0.43814883,	0.445108133,	0.449843755,	0.453104979,	0.455306911,	0.456816526,	0.457848831,	0.458549914,	0.459026973,	0.459352407,	0.459573742,	0.459724639,	0.459827471,	0.459897517,	0.459945224,	0.459977736,	0.45999988,	0.460014969,	0.460025249,	0.460032252,	0.460037023,	0.460040274},
            {0.252708337,	0.273798623,	0.288454012,	0.298654663,	0.305623785,	0.310365741,	0.313631165,	0.315835856,	0.317347329,	0.318380888,	0.319082815,	0.319560444,	0.319886265,	0.320107863,	0.320258939,	0.320361894,	0.320432022,	0.320479786,	0.320512336,	0.320534506,	0.320549613,	0.320559904,	0.320566916,	0.320571693,	0.320574947},
            {0.154204857,	0.175322016,	0.189993598,	0.20020434,	0.207179805,	0.211925821,	0.21519392,	0.217400363,	0.21891301,	0.219947361,	0.220649819,	0.221127808,	0.221453873,	0.221675636,	0.221826825,	0.221929856,	0.222000036,	0.222047835,	0.22208041,	0.222102596,	0.222117714,	0.222128013,	0.22213503,	0.222139811,	0.222143067},
            {0.085291376,	0.106426575,	0.121108896,	0.131326259,	0.138305848,	0.143054485,	0.146324303,	0.148531867,	0.150045263,	0.151080117,	0.151782914,	0.152261131,	0.152587351,	0.152809219,	0.152960478,	0.153063558,	0.153133771,	0.153181593,	0.153214182,	0.153236379,	0.153251504,	0.153261808,	0.153268828,	0.153273611,	0.15327687}
            };
        private static double[,] bc0TableH12A = {   // without epsilon correction
            {13.7476116,	13.74896267,	13.74986974,	13.75048243,	13.75089089,	13.75116364,	13.75134886,	13.75147266,	13.75155693,	13.75161427,	13.75165307,	13.75167942,	13.75169736,	13.75170954,	13.75171785,	13.7517235,	13.75172735,	13.75172997,	13.75173176,	13.75173298,	13.75173381,	13.75173437,	13.75173476,	13.75173502,	13.7517352},
            {11.09123872,	11.09243774,	11.09321708,	11.09373147,	11.09406874,	11.09429131,	11.0944412,	11.09454081,	11.09460833,	11.09465415,	11.09468509,	11.09470607,	11.09472035,	11.09473004,	11.09473664,	11.09474113,	11.09474419,	11.09474627,	11.09474769,	11.09474866,	11.09474932,	11.09474977,	11.09475007,	11.09475028,	11.09475042},
            {8.859249434,	8.860331193,	8.861010271,	8.861446767,	8.861727324,	8.861909784,	8.862031367,	8.862111552,	8.862165627,	8.86220218,	8.862226807,	8.862243474,	8.8622548,	8.862262484,	8.862267713,	8.862271272,	8.862273694,	8.862275343,	8.862276467,	8.862277232,	8.862277753,	8.862278108,	8.86227835,	8.862278514,	8.862278627},
            {7.040840162,	7.041836878,	7.042441542,	7.04281959,	7.043057321,	7.043209378,	7.043309455,	7.043374864,	7.043418694,	7.043448188,	7.043467996,	7.043481373,	7.043490449,	7.0434966,	7.043500784,	7.04350363,	7.043505566,	7.043506884,	7.043507781,	7.043508392,	7.043508809,	7.043509092,	7.043509285,	7.043509417,	7.043509507},
            {5.557828162,	5.558762763,	5.559311871,	5.559645843,	5.559851103,	5.559980031,	5.560063715,	5.560117848,	5.560153851,	5.560177949,	5.560194073,	5.560204933,	5.560212289,	5.560217267,	5.56022065,	5.56022295,	5.560224515,	5.560225579,	5.560226304,	5.560226797,	5.560227134,	5.560227363,	5.560227518,	5.560227625,	5.560227697},
            {4.350401956,	4.351294093,	4.351803716,	4.352105839,	4.352287431,	4.352399418,	4.352471058,	4.352516889,	4.352547123,	4.352567241,	4.352580645,	4.352589646,	4.352595731,	4.352599844,	4.352602636,	4.352604533,	4.352605822,	4.352606699,	4.352607297,	4.352607703,	4.35260798,	4.352608168,	4.352608297,	4.352608384,	4.352608444},
            {3.369472855,	3.370340465,	3.370824877,	3.37110587,	3.371271455,	3.37137186,	3.371435211,	3.371475306,	3.371501544,	3.3715189,	3.371530414,	3.371538124,	3.371543324,	3.371546834,	3.371549214,	3.371550831,	3.371551929,	3.371552675,	3.371553184,	3.37155353,	3.371553765,	3.371553926,	3.371554035,	3.371554109,	3.37155416},
            {2.580537564,	2.581395826,	2.58186687,	2.582135529,	2.582291353,	2.582384529,	2.582442635,	2.582479069,	2.582502742,	2.582518318,	2.582528612,	2.582535486,	2.582540114,	2.582543233,	2.582545347,	2.582546781,	2.582547755,	2.582548417,	2.582548868,	2.582549174,	2.582549383,	2.582549525,	2.582549622,	2.582549688,	2.582549733},
            {1.948153981,	1.949014013,	1.949480242,	1.949742868,	1.949893383,	1.94998242,	1.950037436,	1.950071675,	1.950093794,	1.950108284,	1.950117831,	1.950124191,	1.950128466,	1.950131345,	1.950133293,	1.950134615,	1.950135513,	1.950136122,	1.950136537,	1.95013682,	1.950137012,	1.950137143,	1.950137232,	1.950137293,	1.950137334},
            {1.448175209,	1.449043448,	1.449509894,	1.44977022,	1.449918072,	1.45000481,	1.45005802,	1.450090939,	1.450112107,	1.450125925,	1.450135006,	1.450141044,	1.450145098,	1.450147824,	1.450149669,	1.45015092,	1.450151769,	1.450152346,	1.450152738,	1.450153005,	1.450153187,	1.45015331,	1.450153395,	1.450153452,	1.450153491},
            {1.058024019,	1.058902342,	1.059370721,	1.05963011,	1.059776298,	1.059861446,	1.059913351,	1.059945293,	1.059965747,	1.059979057,	1.059987782,	1.059993575,	1.059997459,	1.060000069,	1.060001835,	1.060003031,	1.060003843,	1.060004394,	1.060004769,	1.060005024,	1.060005198,	1.060005316,	1.060005397,	1.060005452,	1.060005489},
            {0.758363625,	0.759250124,	0.759719481,	0.759977424,	0.760121665,	0.760205058,	0.760255556,	0.760286457,	0.760306156,	0.760318931,	0.760327284,	0.760332819,	0.760336525,	0.760339014,	0.760340696,	0.760341835,	0.760342608,	0.760343133,	0.76034349,	0.760343732,	0.760343898,	0.76034401,	0.760344087,	0.760344139,	0.760344175},
            {0.532540424,	0.533430551,	0.533898131,	0.534152887,	0.534294069,	0.534374983,	0.53442359,	0.534453131,	0.534471859,	0.534483951,	0.534491833,	0.534497043,	0.534500527,	0.534502863,	0.53450444,	0.534505508,	0.534506232,	0.534506724,	0.534507058,	0.534507285,	0.53450744,	0.534507545,	0.534507617,	0.534507666,	0.534507699},
            {0.366172148,	0.367060105,	0.367522359,	0.36777167,	0.367908346,	0.367985838,	0.368031925,	0.36805969,	0.368077165,	0.368088385,	0.368095666,	0.368100465,	0.368103665,	0.368105809,	0.368107254,	0.368108232,	0.368108895,	0.368109345,	0.36810965,	0.368109858,	0.36811,	0.368110096,	0.368110162,	0.368110206,	0.368110237},
            {0.246367368,	0.247247475,	0.247700996,	0.247942738,	0.248073567,	0.248146774,	0.248189769,	0.248215382,	0.248231352,	0.248241528,	0.248248095,	0.248252404,	0.24825527,	0.248257184,	0.248258474,	0.248259345,	0.248259935,	0.248260335,	0.248260607,	0.248260792,	0.248260918,	0.248261004,	0.248261062,	0.248261102,	0.248261129},
            {0.162246294,	0.163114041,	0.163556277,	0.163788936,	0.163913002,	0.163981355,	0.164020891,	0.164044115,	0.164058423,	0.164067452,	0.164073234,	0.164077007,	0.164079505,	0.164081169,	0.164082288,	0.164083043,	0.164083553,	0.1640839,	0.164084135,	0.164084294,	0.164084403,	0.164084477,	0.164084528,	0.164084562,	0.164084585},
            {0.104630472,	0.105483095,	0.10591269,	0.106135581,	0.106252534,	0.10631585,	0.106351824,	0.106372602,	0.106385213,	0.106393073,	0.106398057,	0.106401284,	0.10640341,	0.10640482,	0.106405766,	0.106406402,	0.106406832,	0.106407124,	0.106407321,	0.106407456,	0.106407547,	0.106407609,	0.106407652,	0.10640768,	0.1064077},
            {0.066120721,	0.066957288,	0.067374107,	0.067587373,	0.067697418,	0.067755883,	0.067788447,	0.067806891,	0.067817888,	0.067824637,	0.067828863,	0.067831574,	0.067833346,	0.067834516,	0.067835297,	0.067835822,	0.067836176,	0.067836415,	0.067836577,	0.067836687,	0.067836762,	0.067836813,	0.067836848,	0.067836872,	0.067836888},
            {0.040921323,	0.04174239,	0.042147255,	0.042351664,	0.042455415,	0.042509488,	0.042538978,	0.042555323,	0.04256487,	0.042570623,	0.04257417,	0.042576418,	0.042577874,	0.042578828,	0.042579462,	0.042579887,	0.042580172,	0.042580365,	0.042580496,	0.042580585,	0.042580645,	0.042580686,	0.042580714,	0.042580733,	0.042580745},
            {0.024748931,	0.025555992,	0.025950284,	0.026146955,	0.026245249,	0.026295531,	0.026322375,	0.026336918,	0.026345222,	0.026350121,	0.026353087,	0.026354939,	0.026356124,	0.026356894,	0.026357403,	0.026357742,	0.026357969,	0.026358122,	0.026358226,	0.026358296,	0.026358343,	0.026358376,	0.026358398,	0.026358413,	0.026358423},
            {0.01460658,	0.015401611,	0.015786967,	0.01597716,	0.016070912,	0.016118051,	0.016142707,	0.016155762,	0.016163041,	0.016167236,	0.016169723,	0.016171248,	0.016172211,	0.016172829,	0.016173234,	0.016173503,	0.016173682,	0.016173802,	0.016173883,	0.016173938,	0.016173976,	0.016174001,	0.016174018,	0.01617403,	0.016174038},
            {0.008418384,	0.009203551,	0.009581672,	0.009766658,	0.009856777,	0.00990141,	0.009924325,	0.009936196,	0.009942661,	0.009946298,	0.009948405,	0.009949672,	0.009950457,	0.009950956,	0.009951279,	0.009951491,	0.009951632,	0.009951727,	0.00995179,	0.009951833,	0.009951862,	0.009951882,	0.009951895,	0.009951904,	0.009951911},
            {0.004728855,	0.005506279,	0.005878773,	0.006059735,	0.006147055,	0.006189763,	0.006211341,	0.006222306,	0.006228147,	0.006231357,	0.006233173,	0.006234242,	0.006234892,	0.006235299,	0.006235559,	0.006235729,	0.006235841,	0.006235915,	0.006235965,	0.006235999,	0.006236022,	0.006236037,	0.006236048,	0.006236055,	0.00623606},
            {0.002547059,	0.003318624,	0.003686891,	0.00386484,	0.003950072,	0.003991345,	0.00401193,	0.004022221,	0.004027599,	0.004030491,	0.004032092,	0.004033013,	0.004033563,	0.004033902,	0.004034115,	0.004034253,	0.004034344,	0.004034403,	0.004034443,	0.00403447,	0.004034488,	0.004034501,	0.004034509,	0.004034515,	0.004034518},
            {0.001240592,	0.002007846,	0.002373017,	0.002548768,	0.002632478,	0.002672708,	0.002692569,	0.002702371,	0.002707412,	0.002710074,	0.002711518,	0.002712332,	0.00271281,	0.002713098,	0.002713278,	0.002713393,	0.002713468,	0.002713517,	0.00271355,	0.002713571,	0.002713586,	0.002713596,	0.002713603,	0.002713608,	0.002713611}
            };
        private static double[,] bc0TableH34P = {
            {101.14742305,	101.13674580,	101.13005490,	101.12587716,	101.12328794,	101.12166108,	101.12060806,	101.11992928,	101.11947929,	101.11917888,	101.11897829,	101.11884339,	101.11875211,	101.11869037,	101.11864844,	101.11861994,	101.11860057,	101.11858738,	101.11857841,	101.11857230,	101.11856814,	101.11856530,	101.11856337,	101.11856206,	101.11856116},
            {83.10971953,	83.10437463,	83.10104228,	83.09902399,	83.09782286,	83.09709904,	83.09664804,	83.09636649,	83.09618450,	83.09606531,	83.09598685,	83.09593461,	83.09589951,	83.09587590,	83.09585991,	83.09584907,	83.09584172,	83.09583672,	83.09583331,	83.09583100,	83.09582942,	83.09582835,	83.09582762,	83.09582712,	83.09582678},
            {67.82493679,	67.82428462,	67.82395145,	67.82388384,	67.82394771,	67.82405225,	67.82415613,	67.82424196,	67.82430841,	67.82435751,	67.82439258,	67.82441725,	67.82443446,	67.82444635,	67.82445453,	67.82446014,	67.82446398,	67.82446661,	67.82446840,	67.82446962,	67.82447046,	67.82447103,	67.82447141,	67.82447168,	67.82447186},
            {55.23588584,	55.23923461,	55.24148436,	55.24310999,	55.24427857,	55.24510974,	55.24570194,	55.24611181,	55.24639776,	55.24659571,	55.24673128,	55.24682408,	55.24688763,	55.24693097,	55.24696057,	55.24698077,	55.24699454,	55.24700393,	55.24701032,	55.24701468,	55.24701765,	55.24701968,	55.24702106,	55.24702200,	55.24702264},
            {44.82739768,	44.83416936,	44.83864520,	44.84173874,	44.84386935,	44.84533542,	44.84635532,	44.84704951,	44.84752829,	44.84785710,	44.84808109,	44.84823383,	44.84833818,	44.84840922,	44.84845768,	44.84849073,	44.84851324,	44.84852858,	44.84853904,	44.84854616,	44.84855101,	44.84855432,	44.84855657,	44.84855810,	44.84855915},
            {36.20573874,	36.21547310,	36.22188716,	36.22626500,	36.22924051,	36.23126575,	36.23266313,	36.23360862,	36.23425801,	36.23470269,	36.23500501,	36.23521087,	36.23535138,	36.23544698,	36.23551217,	36.23555660,	36.23558687,	36.23560749,	36.23562154,	36.23563112,	36.23563764,	36.23564208,	36.23564511,	36.23564717,	36.23564858},
            {29.04906025,	29.06139201,	29.06951313,	29.07502655,	29.07875148,	29.08127388,	29.08300747,	29.08417706,	29.08497872,	29.08552689,	29.08589919,	29.08615254,	29.08632537,	29.08644292,	29.08652307,	29.08657769,	29.08661489,	29.08664023,	29.08665750,	29.08666926,	29.08667728,	29.08668274,	29.08668646,	29.08668899,	29.08669072},
            {23.14130121,	23.15592559,	23.16555855,	23.17208080,	23.17647318,	23.17943925,	23.18147329,	23.18284336,	23.18378135,	23.18442222,	23.18485722,	23.18515313,	23.18535494,	23.18549218,	23.18558573,	23.18564948,	23.18569290,	23.18572247,	23.18574263,	23.18575635,	23.18576571,	23.18577208,	23.18577642,	23.18577938,	23.18578139},
            {18.25792423,	18.27459733,	18.28558383,	18.29301109,	18.29800331,	18.30136864,	18.30367335,	18.30522417,	18.30628514,	18.30700965,	18.30750126,	18.30783558,	18.30806356,	18.30821857,	18.30832423,	18.30839623,	18.30844527,	18.30847866,	18.30850142,	18.30851692,	18.30852748,	18.30853468,	18.30853958,	18.30854292,	18.30854520},
            {14.25657690,	14.27507399,	14.28726564,	14.29549926,	14.30102633,	14.30474792,	14.30729427,	14.30900652,	14.31017735,	14.31097661,	14.31151880,	14.31188746,	14.31213883,	14.31230972,	14.31242621,	14.31250558,	14.31255963,	14.31259645,	14.31262154,	14.31263862,	14.31265027,	14.31265820,	14.31266360,	14.31266728,	14.31266979},
            {11.00365883,	11.02376335,	11.03701522,	11.04595769,	11.05195479,	11.05598944,	11.05874812,	11.06060223,	11.06186959,	11.06273454,	11.06332119,	11.06372002,	11.06399194,	11.06417680,	11.06430279,	11.06438864,	11.06444711,	11.06448693,	11.06451406,	11.06453254,	11.06454514,	11.06455372,	11.06455956,	11.06456354,	11.06456625},
            {8.38593073,	8.40742532,	8.42159084,	8.43114285,	8.43754361,	8.44184686,	8.44478764,	8.44676335,	8.44811345,	8.44903468,	8.44965941,	8.45008410,	8.45037362,	8.45057044,	8.45070459,	8.45079599,	8.45085823,	8.45090062,	8.45092951,	8.45094919,	8.45096259,	8.45097173,	8.45097795,	8.45098219,	8.45098507},
            {6.30581125,	6.32847679,	6.34340802,	6.35346916,	6.36020629,	6.36473303,	6.36782514,	6.36990183,	6.37132062,	6.37228855,	6.37294488,	6.37339101,	6.37369513,	6.37390187,	6.37404277,	6.37413877,	6.37420415,	6.37424868,	6.37427902,	6.37429969,	6.37431377,	6.37432336,	6.37432989,	6.37433435,	6.37433738},
            {4.67814156,	4.70176240,	4.71731430,	4.72778624,	4.73479391,	4.73949999,	4.74271336,	4.74487087,	4.74634459,	4.74734984,	4.74803142,	4.74849469,	4.74881047,	4.74902513,	4.74917143,	4.74927110,	4.74933898,	4.74938521,	4.74941672,	4.74943817,	4.74945279,	4.74946275,	4.74946953,	4.74947416,	4.74947731},
            {3.42289170,	3.44726727,	3.46330574,	3.47409793,	3.48131564,	3.48616055,	3.48946760,	3.49168746,	3.49320351,	3.49423751,	3.49493853,	3.49541497,	3.49573973,	3.49596049,	3.49611093,	3.49621343,	3.49628324,	3.49633078,	3.49636318,	3.49638524,	3.49640027,	3.49641051,	3.49641749,	3.49642224,	3.49642548},
            {2.47024559,	2.49519801,	2.51160511,	2.52263830,	2.53001331,	2.53496183,	2.53833860,	2.54060480,	2.54215226,	2.54320759,	2.54392300,	2.54440921,	2.54474062,	2.54496589,	2.54511940,	2.54522400,	2.54529523,	2.54534374,	2.54537679,	2.54539931,	2.54541465,	2.54542510,	2.54543222,	2.54543707,	2.54544037},
            {1.75784138,	1.78322158,	1.79989935,	1.81110815,	1.81859712,	1.82362039,	1.82704732,	1.82934677,	1.83091674,	1.83198733,	1.83271305,	1.83320624,	1.83354240,	1.83377089,	1.83392660,	1.83403269,	1.83410494,	1.83415414,	1.83418767,	1.83421050,	1.83422606,	1.83423666,	1.83424388,	1.83424880,	1.83425216},
            {1.23260186,	1.25829077,	1.27516175,	1.28649486,	1.29406396,	1.29913953,	1.30260142,	1.30492401,	1.30650961,	1.30759078,	1.30832364,	1.30882167,	1.30916111,	1.30939184,	1.30954907,	1.30965619,	1.30972914,	1.30977882,	1.30981268,	1.30983574,	1.30985145,	1.30986215,	1.30986944,	1.30987441,	1.30987779},
            {0.85015904,	0.87606591,	0.89307175,	0.90449079,	0.91211488,	0.91722615,	0.92071182,	0.92305008,	0.92464625,	0.92573458,	0.92647225,	0.92697354,	0.92731520,	0.92754743,	0.92770568,	0.92781350,	0.92788693,	0.92793693,	0.92797101,	0.92799421,	0.92801003,	0.92802080,	0.92802814,	0.92803314,	0.92803654},
            {0.57458084,	0.60063893,	0.61773717,	0.62921450,	0.63687559,	0.64201072,	0.64551221,	0.64786087,	0.64946405,	0.65055709,	0.65129795,	0.65180139,	0.65214451,	0.65237772,	0.65253665,	0.65264493,	0.65271867,	0.65276889,	0.65280310,	0.65282641,	0.65284229,	0.65285311,	0.65286048,	0.65286550,	0.65286892},
            {0.37772277,	0.40388407,	0.42104453,	0.43256065,	0.44024614,	0.44539690,	0.44890869,	0.45126410,	0.45287180,	0.45396789,	0.45471079,	0.45521562,	0.45555968,	0.45579353,	0.45595290,	0.45606147,	0.45613541,	0.45618576,	0.45622007,	0.45624344,	0.45625936,	0.45627021,	0.45627760,	0.45628263,	0.45628606},
            {0.23828640,	0.26451698,	0.28171859,	0.29326005,	0.30096130,	0.30612206,	0.30964041,	0.31200008,	0.31361064,	0.31470865,	0.31545284,	0.31595854,	0.31630318,	0.31653744,	0.31669707,	0.31680583,	0.31687989,	0.31693033,	0.31696470,	0.31698811,	0.31700406,	0.31701493,	0.31702233,	0.31702737,	0.31703081},
            {0.14034959,	0.16662612,	0.18385461,	0.19541238,	0.20312365,	0.20829072,	0.21181317,	0.21417550,	0.21578782,	0.21688702,	0.21763201,	0.21813824,	0.21848325,	0.21871775,	0.21887755,	0.21898642,	0.21906056,	0.21911105,	0.21914546,	0.21916889,	0.21918486,	0.21919573,	0.21920314,	0.21920819,	0.21921163},
            {0.07207353,	0.09838041,	0.11562639,	0.12719463,	0.13491226,	0.14008329,	0.14360830,	0.14597227,	0.14758568,	0.14868561,	0.14943108,	0.14993764,	0.15028287,	0.15051752,	0.15067743,	0.15078636,	0.15086055,	0.15091108,	0.15094550,	0.15096895,	0.15098493,	0.15099581,	0.15100323,	0.15100828,	0.15101172},
            {0.02474846,	0.05107549,	0.06833294,	0.07990796,	0.08762967,	0.09280321,	0.09632982,	0.09869483,	0.10030892,	0.10140930,	0.10215508,	0.10266184,	0.10300721,	0.10324195,	0.10340191,	0.10351090,	0.10358511,	0.10363566,	0.10367010,	0.10369356,	0.10370954,	0.10372043,	0.10372784,	0.10373290,	0.10373634}
            };
        private static double[,] bc0TableH34A = {
            {12.84201745,	12.84250409,	12.84314600,	12.84372819,	12.84418585,	12.84452374,	12.84476846,	12.84493910,	12.84505856,	12.84514139,	12.84519817,	12.84523705,	12.84526368,	12.84528185,	12.84529426,	12.84530272,	12.84530849,	12.84531243,	12.84531511,	12.84531694,	12.84531818,	12.84531903,	12.84531961,	12.84532000,	12.84532027},
            {10.22562189,	10.22573213,	10.22604935,	10.22637836,	10.22665127,	10.22685832,	10.22701061,	10.22711781,	10.22719331,	10.22724586,	10.22728198,	10.22730675,	10.22732374,	10.22733533,	10.22734326,	10.22734867,	10.22735236,	10.22735487,	10.22735658,	10.22735775,	10.22735855,	10.22735909,	10.22735946,	10.22735971,	10.22735988},
            {8.03893904,	8.03878575,	8.03886332,	8.03900084,	8.03913213,	8.03923805,	8.03931854,	8.03937630,	8.03941745,	8.03944632,	8.03946625,	8.03947997,	8.03948939,	8.03949584,	8.03950025,	8.03950326,	8.03950531,	8.03950671,	8.03950767,	8.03950832,	8.03950876,	8.03950907,	8.03950927,	8.03950941,	8.03950951},
            {6.27044893,	6.27011183,	6.27001336,	6.27000707,	6.27003071,	6.27005923,	6.27008455,	6.27010419,	6.27011883,	6.27012938,	6.27013679,	6.27014195,	6.27014552,	6.27014798,	6.27014966,	6.27015081,	6.27015160,	6.27015214,	6.27015250,	6.27015276,	6.27015293,	6.27015304,	6.27015312,	6.27015318,	6.27015321},
            {4.84272363,	4.84225736,	4.84202804,	4.84191251,	4.84185346,	4.84182214,	4.84180462,	4.84179461,	4.84178857,	4.84178483,	4.84178247,	4.84178094,	4.84177994,	4.84177927,	4.84177882,	4.84177852,	4.84177832,	4.84177818,	4.84177809,	4.84177803,	4.84177798,	4.84177795,	4.84177793,	4.84177792,	4.84177791},
            {3.69579817,	3.69524032,	3.69491243,	3.69471275,	3.69458933,	3.69451114,	3.69445994,	3.69442655,	3.69440421,	3.69438917,	3.69437908,	3.69437226,	3.69436764,	3.69436450,	3.69436237,	3.69436092,	3.69435994,	3.69435926,	3.69435881,	3.69435849,	3.69435828,	3.69435814,	3.69435804,	3.69435797,	3.69435793},
            {2.78022365,	2.77959870,	2.77919434,	2.77892816,	2.77875338,	2.77863762,	2.77855933,	2.77850712,	2.77847161,	2.77844746,	2.77843113,	2.77842004,	2.77841248,	2.77840735,	2.77840386,	2.77840148,	2.77839986,	2.77839875,	2.77839800,	2.77839749,	2.77839714,	2.77839690,	2.77839674,	2.77839663,	2.77839656},
            {2.06031802,	2.05964090,	2.05917486,	2.05885440,	2.05863748,	2.05849078,	2.05839016,	2.05832240,	2.05827602,	2.05824434,	2.05822283,	2.05820821,	2.05819823,	2.05819145,	2.05818683,	2.05818368,	2.05818153,	2.05818007,	2.05817908,	2.05817840,	2.05817794,	2.05817762,	2.05817741,	2.05817726,	2.05817716},
            {1.49942267,	1.49869953,	1.49817973,	1.49781212,	1.49755864,	1.49738512,	1.49726514,	1.49718391,	1.49712810,	1.49708989,	1.49706391,	1.49704622,	1.49703415,	1.49702594,	1.49702034,	1.49701652,	1.49701392,	1.49701215,	1.49701094,	1.49701012,	1.49700956,	1.49700918,	1.49700892,	1.49700874,	1.49700862},
            {1.07109897,	1.07032935,	1.06975876,	1.06934752,	1.06906053,	1.06886256,	1.06872498,	1.06863151,	1.06856716,	1.06852303,	1.06849300,	1.06847254,	1.06845857,	1.06844907,	1.06844258,	1.06843816,	1.06843515,	1.06843310,	1.06843170,	1.06843075,	1.06843010,	1.06842966,	1.06842936,	1.06842915,	1.06842901},
            {0.75029687,	0.74947613,	0.74885449,	0.74840078,	0.74808165,	0.74786043,	0.74770619,	0.74760119,	0.74752880,	0.74747911,	0.74744528,	0.74742222,	0.74740646,	0.74739574,	0.74738843,	0.74738344,	0.74738005,	0.74737773,	0.74737616,	0.74737508,	0.74737435,	0.74737385,	0.74737351,	0.74737328,	0.74737312},
            {0.51515690,	0.51427900,	0.51360487,	0.51310891,	0.51275835,	0.51251459,	0.51234431,	0.51222824,	0.51214814,	0.51209314,	0.51205567,	0.51203012,	0.51201267,	0.51200079,	0.51199268,	0.51198716,	0.51198339,	0.51198083,	0.51197908,	0.51197789,	0.51197708,	0.51197653,	0.51197615,	0.51197589,	0.51197572},
            {0.34683287,	0.34589288,	0.34516537,	0.34462766,	0.34424653,	0.34398104,	0.34379538,	0.34366872,	0.34358129,	0.34352122,	0.34348030,	0.34345239,	0.34343332,	0.34342034,	0.34341149,	0.34340545,	0.34340134,	0.34339853,	0.34339662,	0.34339532,	0.34339444,	0.34339383,	0.34339342,	0.34339314,	0.34339295},
            {0.22939944,	0.22839535,	0.22761533,	0.22703750,	0.22662736,	0.22634142,	0.22614135,	0.22600481,	0.22591054,	0.22584575,	0.22580162,	0.22577151,	0.22575095,	0.22573695,	0.22572739,	0.22572088,	0.22571644,	0.22571342,	0.22571136,	0.22570996,	0.22570900,	0.22570835,	0.22570791,	0.22570760,	0.22570740},
            {0.14941879,	0.14835202,	0.14752243,	0.14690741,	0.14647067,	0.14616609,	0.14595293,	0.14580744,	0.14570698,	0.14563795,	0.14559091,	0.14555883,	0.14553691,	0.14552199,	0.14551181,	0.14550487,	0.14550014,	0.14549692,	0.14549472,	0.14549323,	0.14549221,	0.14549151,	0.14549104,	0.14549072,	0.14549050},
            {0.09627674,	0.09515191,	0.09427758,	0.09362947,	0.09316924,	0.09284829,	0.09262368,	0.09247038,	0.09236453,	0.09229179,	0.09224222,	0.09220842,	0.09218533,	0.09216961,	0.09215888,	0.09215157,	0.09214658,	0.09214319,	0.09214087,	0.09213930,	0.09213822,	0.09213749,	0.09213699,	0.09213665,	0.09213642},
            {0.06175773,	0.06058168,	0.05966865,	0.05899223,	0.05851204,	0.05817724,	0.05794295,	0.05778307,	0.05767268,	0.05759682,	0.05754513,	0.05750988,	0.05748580,	0.05746941,	0.05745822,	0.05745059,	0.05744540,	0.05744186,	0.05743945,	0.05743780,	0.05743668,	0.05743592,	0.05743540,	0.05743504,	0.05743480},
            {0.03980251,	0.03858323,	0.03763801,	0.03693824,	0.03644167,	0.03609554,	0.03585337,	0.03568812,	0.03557403,	0.03549564,	0.03544222,	0.03540580,	0.03538091,	0.03536397,	0.03535241,	0.03534453,	0.03533916,	0.03533551,	0.03533301,	0.03533131,	0.03533016,	0.03532937,	0.03532883,	0.03532847,	0.03532822},
            {0.02607801,	0.02482356,	0.02385247,	0.02313404,	0.02262446,	0.02226933,	0.02202092,	0.02185143,	0.02173442,	0.02165402,	0.02159925,	0.02156190,	0.02153638,	0.02151900,	0.02150715,	0.02149907,	0.02149357,	0.02148981,	0.02148726,	0.02148552,	0.02148433,	0.02148352,	0.02148297,	0.02148259,	0.02148234},
            {0.01762527,	0.01634307,	0.01535173,	0.01461880,	0.01409912,	0.01373705,	0.01348381,	0.01331105,	0.01319178,	0.01310984,	0.01305402,	0.01301595,	0.01298994,	0.01297224,	0.01296016,	0.01295192,	0.01294631,	0.01294249,	0.01293988,	0.01293811,	0.01293690,	0.01293608,	0.01293551,	0.01293513,	0.01293487},
            {0.01250990,	0.01120631,	0.01019949,	0.00945551,	0.00892817,	0.00856083,	0.00830394,	0.00812870,	0.00800774,	0.00792463,	0.00786802,	0.00782941,	0.00780303,	0.00778508,	0.00777283,	0.00776447,	0.00775878,	0.00775491,	0.00775226,	0.00775046,	0.00774924,	0.00774840,	0.00774783,	0.00774745,	0.00774718},
            {0.00948162,	0.00816191,	0.00714350,	0.00639129,	0.00585824,	0.00548699,	0.00522739,	0.00505032,	0.00492809,	0.00484413,	0.00478692,	0.00474791,	0.00472126,	0.00470312,	0.00469075,	0.00468231,	0.00467656,	0.00467264,	0.00466997,	0.00466815,	0.00466691,	0.00466607,	0.00466550,	0.00466510,	0.00466484},
            {0.00772272,	0.00639114,	0.00536423,	0.00460599,	0.00406879,	0.00369468,	0.00343311,	0.00325471,	0.00313156,	0.00304697,	0.00298933,	0.00295004,	0.00292319,	0.00290491,	0.00289244,	0.00288394,	0.00287815,	0.00287420,	0.00287152,	0.00286968,	0.00286843,	0.00286758,	0.00286700,	0.00286661,	0.00286634},
            {0.00670725,	0.00536708,	0.00433405,	0.00357148,	0.00303130,	0.00265515,	0.00239217,	0.00221281,	0.00208901,	0.00200396,	0.00194603,	0.00190652,	0.00187953,	0.00186116,	0.00184862,	0.00184008,	0.00183425,	0.00183029,	0.00182758,	0.00182574,	0.00182449,	0.00182363,	0.00182305,	0.00182265,	0.00182238},
            {0.00611296,	0.00476667,	0.00372930,	0.00296367,	0.00242137,	0.00204378,	0.00177980,	0.00159976,	0.00147550,	0.00139014,	0.00133198,	0.00129233,	0.00126524,	0.00124680,	0.00123422,	0.00122564,	0.00121980,	0.00121581,	0.00121310,	0.00121125,	0.00120999,	0.00120914,	0.00120855,	0.00120815,	0.00120788}
            };
        private static double[,] bc0TableL12P = {
            {50.05413800,	50.05813759,	50.06087925,	50.06277788,	50.06407308,	50.06495427,	50.06556130,	50.06597131,	50.06625252,	50.06644487,	50.06657553,	50.06666445,	50.06672512,	50.06676638,	50.06679452,	50.06681369,	50.06682675,	50.06683565,	50.06684171,	50.06684584,	50.06684865,	50.06685057,	50.06685187,	50.06685276,	50.06685337},
            {41.01221167,	41.01637395,	41.01922225,	41.02119241,	41.02253530,	41.02344844,	41.02407723,	41.02450183,	41.02479299,	41.02499213,	41.02512739,	41.02521944,	41.02528223,	41.02532494,	41.02535406,	41.02537391,	41.02538743,	41.02539663,	41.02540291,	41.02540718,	41.02541009,	41.02541208,	41.02541343,	41.02541435,	41.02541498},
            {33.34009521,	33.34439444,	33.34733281,	33.34936352,	33.35074687,	33.35168713,	33.35233441,	33.35277142,	33.35307105,	33.35327596,	33.35341513,	33.35350984,	33.35357445,	33.35361839,	33.35364835,	33.35366877,	33.35368268,	33.35369215,	33.35369860,	33.35370300,	33.35370600,	33.35370804,	33.35370943,	33.35371038,	33.35371102},
            {27.01349404,	27.01791200,	27.02092890,	27.02301262,	27.02443148,	27.02539560,	27.02605918,	27.02650713,	27.02681423,	27.02702424,	27.02716687,	27.02726393,	27.02733014,	27.02737517,	27.02740587,	27.02742679,	27.02744104,	27.02745075,	27.02745736,	27.02746187,	27.02746494,	27.02746703,	27.02746846,	27.02746943,	27.02747009},
            {21.77945673,	21.78398581,	21.78707669,	21.78921059,	21.79066319,	21.79165003,	21.79232915,	21.79278755,	21.79310180,	21.79331668,	21.79346261,	21.79356192,	21.79362966,	21.79367573,	21.79370715,	21.79372855,	21.79374313,	21.79375306,	21.79375983,	21.79376444,	21.79376758,	21.79376972,	21.79377118,	21.79377217,	21.79377285},
            {17.44596244,	17.45060189,	17.45376668,	17.45595093,	17.45743748,	17.45844723,	17.45914205,	17.45961101,	17.45993248,	17.46015229,	17.46030157,	17.46040315,	17.46047245,	17.46051958,	17.46055171,	17.46057360,	17.46058852,	17.46059868,	17.46060560,	17.46061031,	17.46061353,	17.46061572,	17.46061721,	17.46061822,	17.46061892},
            {13.85695926,	13.86171137,	13.86495190,	13.86718788,	13.86870938,	13.86974275,	13.87045376,	13.87093363,	13.87126257,	13.87148748,	13.87164022,	13.87174415,	13.87181505,	13.87186327,	13.87189614,	13.87191855,	13.87193381,	13.87194420,	13.87195128,	13.87195611,	13.87195939,	13.87196163,	13.87196316,	13.87196420,	13.87196491},
            {10.90813231,	10.91299838,	10.91631569,	10.91860417,	10.92016118,	10.92121857,	10.92194606,	10.92243703,	10.92277356,	10.92300366,	10.92315992,	10.92326625,	10.92333878,	10.92338811,	10.92342174,	10.92344466,	10.92346027,	10.92347090,	10.92347815,	10.92348309,	10.92348645,	10.92348874,	10.92349030,	10.92349136,	10.92349209},
            {8.48943669,	8.49441571,	8.49780912,	8.50014968,	8.50174192,	8.50282313,	8.50356697,	8.50406896,	8.50441302,	8.50464828,	8.50480803,	8.50491674,	8.50499089,	8.50504133,	8.50507571,	8.50509914,	8.50511510,	8.50512597,	8.50513338,	8.50513842,	8.50514186,	8.50514420,	8.50514580,	8.50514689,	8.50514763},
            {6.52981946,	6.53490590,	6.53837164,	6.54076166,	6.54238736,	6.54349120,	6.54425057,	6.54476300,	6.54511423,	6.54535437,	6.54551745,	6.54562841,	6.54570410,	6.54575558,	6.54579068,	6.54581460,	6.54583089,	6.54584198,	6.54584954,	6.54585469,	6.54585820,	6.54586060,	6.54586222,	6.54586333,	6.54586409},
            {4.96013000,	4.96531408,	4.96884547,	4.97128037,	4.97293638,	4.97406072,	4.97483415,	4.97535605,	4.97571376,	4.97595833,	4.97612441,	4.97623741,	4.97631450,	4.97636692,	4.97640267,	4.97642702,	4.97644361,	4.97645491,	4.97646262,	4.97646786,	4.97647143,	4.97647387,	4.97647553,	4.97647666,	4.97647743},
            {3.71929597,	3.72456465,	3.72815284,	3.73062648,	3.73230866,	3.73345069,	3.73423623,	3.73476629,	3.73512958,	3.73537796,	3.73554663,	3.73566140,	3.73573968,	3.73579293,	3.73582922,	3.73585396,	3.73587081,	3.73588229,	3.73589011,	3.73589543,	3.73589906,	3.73590153,	3.73590322,	3.73590437,	3.73590515},
            {2.75289474,	2.75823330,	2.76186827,	2.76437378,	2.76607746,	2.76723399,	2.76802948,	2.76856624,	2.76893411,	2.76918561,	2.76935640,	2.76947261,	2.76955188,	2.76960579,	2.76964254,	2.76966759,	2.76968465,	2.76969627,	2.76970419,	2.76970958,	2.76971326,	2.76971576,	2.76971747,	2.76971863,	2.76971942},
            {2.01270980,	2.01810340,	2.02177512,	2.02430562,	2.02602613,	2.02719401,	2.02799727,	2.02853925,	2.02891069,	2.02916464,	2.02933709,	2.02945442,	2.02953446,	2.02958889,	2.02962600,	2.02965129,	2.02966852,	2.02968025,	2.02968824,	2.02969369,	2.02969740,	2.02969993,	2.02970165,	2.02970282,	2.02970362},
            {1.45415375,	1.45958899,	1.46328843,	1.46583773,	1.46757088,	1.46874728,	1.46955637,	1.47010227,	1.47047640,	1.47073217,	1.47090586,	1.47102404,	1.47110465,	1.47115947,	1.47119685,	1.47122232,	1.47123967,	1.47125149,	1.47125954,	1.47126502,	1.47126876,	1.47127131,	1.47127304,	1.47127422,	1.47127503},
            {1.03878085,	1.04424649,	1.04796608,	1.05052902,	1.05227132,	1.05345389,	1.05426719,	1.05481592,	1.05519198,	1.05544907,	1.05562365,	1.05574244,	1.05582347,	1.05587857,	1.05591614,	1.05594174,	1.05595918,	1.05597106,	1.05597915,	1.05598467,	1.05598842,	1.05599098,	1.05599272,	1.05599391,	1.05599472},
            {0.73356776,	0.73905482,	0.74278855,	0.74536103,	0.74710973,	0.74829659,	0.74911282,	0.74966352,	0.75004092,	0.75029894,	0.75047414,	0.75059335,	0.75067467,	0.75072997,	0.75076767,	0.75079336,	0.75081086,	0.75082278,	0.75083091,	0.75083644,	0.75084021,	0.75084278,	0.75084453,	0.75084572,	0.75084653},
            {0.51202350,	0.51752509,	0.52126838,	0.52384728,	0.52560027,	0.52679001,	0.52760820,	0.52816022,	0.52853852,	0.52879715,	0.52897277,	0.52909226,	0.52917376,	0.52922920,	0.52926699,	0.52929274,	0.52931028,	0.52932223,	0.52933037,	0.52933592,	0.52933970,	0.52934227,	0.52934403,	0.52934522,	0.52934604},
            {0.35323109,	0.35874224,	0.36249177,	0.36507485,	0.36683063,	0.36802223,	0.36884169,	0.36939456,	0.36977344,	0.37003246,	0.37020835,	0.37032802,	0.37040965,	0.37046517,	0.37050302,	0.37052881,	0.37054638,	0.37055835,	0.37056650,	0.37057206,	0.37057584,	0.37057842,	0.37058017,	0.37058137,	0.37058219},
            {0.24077269,	0.24629002,	0.25004355,	0.25262931,	0.25438685,	0.25557963,	0.25639990,	0.25695331,	0.25733256,	0.25759183,	0.25776788,	0.25788767,	0.25796938,	0.25802495,	0.25806284,	0.25808865,	0.25810624,	0.25811822,	0.25812638,	0.25813194,	0.25813573,	0.25813831,	0.25814007,	0.25814126,	0.25814208},
            {0.16187849,	0.16739980,	0.17115590,	0.17374336,	0.17550203,	0.17669556,	0.17751634,	0.17807009,	0.17844957,	0.17870900,	0.17888516,	0.17900502,	0.17908678,	0.17914239,	0.17918030,	0.17920613,	0.17922372,	0.17923571,	0.17924388,	0.17924944,	0.17925323,	0.17925581,	0.17925757,	0.17925877,	0.17925959},
            {0.10689269,	0.11241660,	0.11617438,	0.11876294,	0.12052234,	0.12171636,	0.12253746,	0.12309143,	0.12347106,	0.12373059,	0.12390682,	0.12402673,	0.12410852,	0.12416415,	0.12420207,	0.12422791,	0.12424552,	0.12425750,	0.12426567,	0.12427124,	0.12427503,	0.12427761,	0.12427937,	0.12428057,	0.12428139},
            {0.06871790,	0.07424356,	0.07800245,	0.08059174,	0.08235163,	0.08354597,	0.08436729,	0.08492140,	0.08530113,	0.08556073,	0.08573701,	0.08585694,	0.08593876,	0.08599440,	0.08603233,	0.08605818,	0.08607579,	0.08608778,	0.08609595,	0.08610152,	0.08610531,	0.08610789,	0.08610965,	0.08611085,	0.08611167},
            {0.04226478,	0.04779164,	0.05155130,	0.05414110,	0.05590132,	0.05709587,	0.05791734,	0.05847156,	0.05885135,	0.05911100,	0.05928731,	0.05940727,	0.05948909,	0.05954474,	0.05958268,	0.05960854,	0.05962615,	0.05963814,	0.05964631,	0.05965188,	0.05965567,	0.05965826,	0.05966002,	0.05966122,	0.05966204},
            {0.02394355,	0.02947127,	0.03323147,	0.03582163,	0.03758208,	0.03877679,	0.03959837,	0.04015266,	0.04053250,	0.04079218,	0.04096851,	0.04108848,	0.04117032,	0.04122598,	0.04126392,	0.04128978,	0.04130739,	0.04131939,	0.04132756,	0.04133313,	0.04133692,	0.04133951,	0.04134127,	0.04134247,	0.04134328}
            };
        private static double[,] bc0TableL12A = {
            {6.09503779,	6.09525857,	6.09540220,	6.09549803,	6.09556171,	6.09560425,	6.09563319,	6.09565257,	6.09566578,	6.09567478,	6.09568087,	6.09568502,	6.09568784,	6.09568975,	6.09569106,	6.09569195,	6.09569256,	6.09569297,	6.09569325,	6.09569344,	6.09569357,	6.09569366,	6.09569372,	6.09569376,	6.09569379},
            {4.80369466,	4.80389339,	4.80402143,	4.80410625,	4.80416231,	4.80419964,	4.80422496,	4.80424188,	4.80425341,	4.80426126,	4.80426657,	4.80427017,	4.80427263,	4.80427430,	4.80427544,	4.80427621,	4.80427674,	4.80427710,	4.80427734,	4.80427751,	4.80427762,	4.80427770,	4.80427775,	4.80427779,	4.80427781},
            {3.72929217,	3.72947511,	3.72959191,	3.72966875,	3.72971930,	3.72975282,	3.72977551,	3.72979065,	3.72980095,	3.72980795,	3.72981269,	3.72981591,	3.72981810,	3.72981959,	3.72982060,	3.72982129,	3.72982176,	3.72982208,	3.72982230,	3.72982245,	3.72982255,	3.72982262,	3.72982266,	3.72982270,	3.72982272},
            {2.86615201,	2.86632494,	2.86643450,	2.86650617,	2.86655310,	2.86658414,	2.86660510,	2.86661907,	2.86662855,	2.86663500,	2.86663936,	2.86664232,	2.86664434,	2.86664570,	2.86664664,	2.86664727,	2.86664770,	2.86664800,	2.86664820,	2.86664833,	2.86664843,	2.86664849,	2.86664853,	2.86664856,	2.86664858},
            {2.17565402,	2.17582123,	2.17592654,	2.17599510,	2.17603986,	2.17606937,	2.17608927,	2.17610252,	2.17611151,	2.17611761,	2.17612174,	2.17612454,	2.17612644,	2.17612774,	2.17612862,	2.17612922,	2.17612963,	2.17612990,	2.17613009,	2.17613022,	2.17613031,	2.17613037,	2.17613041,	2.17613044,	2.17613046},
            {1.62765918,	1.62782346,	1.62792642,	1.62799322,	1.62803671,	1.62806533,	1.62808460,	1.62809741,	1.62810610,	1.62811200,	1.62811598,	1.62811869,	1.62812053,	1.62812177,	1.62812263,	1.62812320,	1.62812360,	1.62812387,	1.62812405,	1.62812418,	1.62812426,	1.62812432,	1.62812436,	1.62812438,	1.62812440},
            {1.19698853,	1.19715120,	1.19725275,	1.19731843,	1.19736109,	1.19738912,	1.19740796,	1.19742048,	1.19742897,	1.19743473,	1.19743862,	1.19744125,	1.19744305,	1.19744427,	1.19744510,	1.19744566,	1.19744605,	1.19744631,	1.19744649,	1.19744661,	1.19744669,	1.19744675,	1.19744679,	1.19744681,	1.19744683},
            {0.86489281,	0.86505403,	0.86515429,	0.86521894,	0.86526083,	0.86528832,	0.86530678,	0.86531903,	0.86532732,	0.86533295,	0.86533676,	0.86533933,	0.86534109,	0.86534228,	0.86534309,	0.86534364,	0.86534402,	0.86534427,	0.86534445,	0.86534456,	0.86534465,	0.86534470,	0.86534474,	0.86534476,	0.86534478},
            {0.61218867,	0.61234773,	0.61244625,	0.61250958,	0.61255050,	0.61257731,	0.61259528,	0.61260720,	0.61261527,	0.61262074,	0.61262444,	0.61262694,	0.61262864,	0.61262980,	0.61263059,	0.61263112,	0.61263149,	0.61263174,	0.61263191,	0.61263202,	0.61263210,	0.61263215,	0.61263219,	0.61263222,	0.61263223},
            {0.42446950,	0.42462529,	0.42472132,	0.42478282,	0.42482245,	0.42484835,	0.42486569,	0.42487718,	0.42488495,	0.42489021,	0.42489377,	0.42489618,	0.42489781,	0.42489893,	0.42489968,	0.42490020,	0.42490055,	0.42490079,	0.42490095,	0.42490106,	0.42490114,	0.42490119,	0.42490122,	0.42490125,	0.42490126},
            {0.28816111,	0.28831245,	0.28840524,	0.28846439,	0.28850239,	0.28852715,	0.28854371,	0.28855466,	0.28856206,	0.28856707,	0.28857045,	0.28857274,	0.28857430,	0.28857535,	0.28857607,	0.28857656,	0.28857690,	0.28857712,	0.28857728,	0.28857738,	0.28857746,	0.28857750,	0.28857754,	0.28857756,	0.28857758},
            {0.19153269,	0.19167866,	0.19176762,	0.19182405,	0.19186015,	0.19188362,	0.19189927,	0.19190960,	0.19191658,	0.19192130,	0.19192448,	0.19192664,	0.19192811,	0.19192910,	0.19192978,	0.19193024,	0.19193055,	0.19193077,	0.19193091,	0.19193101,	0.19193108,	0.19193112,	0.19193116,	0.19193118,	0.19193119},
            {0.12472542,	0.12486556,	0.12495040,	0.12500392,	0.12503802,	0.12506011,	0.12507480,	0.12508449,	0.12509103,	0.12509544,	0.12509842,	0.12510043,	0.12510180,	0.12510273,	0.12510337,	0.12510380,	0.12510409,	0.12510429,	0.12510442,	0.12510452,	0.12510458,	0.12510462,	0.12510465,	0.12510467,	0.12510469},
            {0.07971978,	0.07985408,	0.07993484,	0.07998550,	0.08001762,	0.08003836,	0.08005213,	0.08006118,	0.08006728,	0.08007140,	0.08007418,	0.08007605,	0.08007733,	0.08007819,	0.08007878,	0.08007918,	0.08007946,	0.08007964,	0.08007977,	0.08007986,	0.08007991,	0.08007995,	0.08007998,	0.08008000,	0.08008001},
            {0.05006479,	0.05019366,	0.05027064,	0.05031865,	0.05034896,	0.05036846,	0.05038137,	0.05038984,	0.05039555,	0.05039939,	0.05040198,	0.05040374,	0.05040492,	0.05040573,	0.05040628,	0.05040665,	0.05040691,	0.05040708,	0.05040720,	0.05040728,	0.05040733,	0.05040737,	0.05040740,	0.05040741,	0.05040743},
            {0.03092578,	0.03104986,	0.03112351,	0.03116921,	0.03119793,	0.03121634,	0.03122850,	0.03123647,	0.03124183,	0.03124544,	0.03124787,	0.03124951,	0.03125062,	0.03125138,	0.03125189,	0.03125224,	0.03125248,	0.03125264,	0.03125275,	0.03125283,	0.03125288,	0.03125291,	0.03125294,	0.03125295,	0.03125296},
            {0.01883965,	0.01895967,	0.01903052,	0.01907428,	0.01910167,	0.01911917,	0.01913071,	0.01913825,	0.01914332,	0.01914673,	0.01914902,	0.01915057,	0.01915162,	0.01915234,	0.01915282,	0.01915315,	0.01915338,	0.01915353,	0.01915363,	0.01915370,	0.01915375,	0.01915379,	0.01915381,	0.01915382,	0.01915383},
            {0.01141447,	0.01153120,	0.01159979,	0.01164197,	0.01166829,	0.01168506,	0.01169609,	0.01170330,	0.01170813,	0.01171138,	0.01171356,	0.01171504,	0.01171604,	0.01171672,	0.01171718,	0.01171749,	0.01171771,	0.01171785,	0.01171795,	0.01171802,	0.01171807,	0.01171810,	0.01171812,	0.01171813,	0.01171814},
            {0.00697387,	0.00708803,	0.00715486,	0.00719582,	0.00722130,	0.00723751,	0.00724815,	0.00725509,	0.00725974,	0.00726287,	0.00726497,	0.00726638,	0.00726735,	0.00726800,	0.00726844,	0.00726874,	0.00726895,	0.00726909,	0.00726918,	0.00726925,	0.00726929,	0.00726932,	0.00726934,	0.00726936,	0.00726937},
            {0.00436050,	0.00447273,	0.00453823,	0.00457827,	0.00460312,	0.00461890,	0.00462925,	0.00463599,	0.00464050,	0.00464354,	0.00464557,	0.00464695,	0.00464788,	0.00464851,	0.00464894,	0.00464924,	0.00464943,	0.00464957,	0.00464966,	0.00464972,	0.00464977,	0.00464980,	0.00464982,	0.00464983,	0.00464984},
            {0.00281886,	0.00292967,	0.00299420,	0.00303356,	0.00305795,	0.00307342,	0.00308355,	0.00309015,	0.00309456,	0.00309753,	0.00309952,	0.00310086,	0.00310177,	0.00310239,	0.00310281,	0.00310310,	0.00310329,	0.00310342,	0.00310351,	0.00310358,	0.00310362,	0.00310365,	0.00310367,	0.00310368,	0.00310369},
            {0.00188899,	0.00199878,	0.00206260,	0.00210148,	0.00212554,	0.00214078,	0.00215076,	0.00215725,	0.00216159,	0.00216451,	0.00216647,	0.00216779,	0.00216868,	0.00216929,	0.00216970,	0.00216998,	0.00217018,	0.00217031,	0.00217039,	0.00217045,	0.00217050,	0.00217052,	0.00217054,	0.00217056,	0.00217056},
            {0.00130568,	0.00141473,	0.00147806,	0.00151659,	0.00154041,	0.00155550,	0.00156536,	0.00157178,	0.00157607,	0.00157895,	0.00158089,	0.00158219,	0.00158307,	0.00158367,	0.00158408,	0.00158436,	0.00158455,	0.00158468,	0.00158476,	0.00158482,	0.00158486,	0.00158489,	0.00158491,	0.00158492,	0.00158493},
            {0.00092108,	0.00102961,	0.00109258,	0.00113087,	0.00115452,	0.00116949,	0.00117928,	0.00118564,	0.00118990,	0.00119276,	0.00119467,	0.00119597,	0.00119684,	0.00119744,	0.00119784,	0.00119812,	0.00119830,	0.00119843,	0.00119852,	0.00119858,	0.00119862,	0.00119864,	0.00119866,	0.00119867,	0.00119868},
            {0.00065381,	0.00076197,	0.00082469,	0.00086280,	0.00088634,	0.00090123,	0.00091096,	0.00091729,	0.00092151,	0.00092435,	0.00092626,	0.00092754,	0.00092842,	0.00092901,	0.00092941,	0.00092968,	0.00092987,	0.00092999,	0.00093008,	0.00093014,	0.00093018,	0.00093020,	0.00093022,	0.00093023,	0.00093024}
            };
        private static double[,] bc0TableL34P = {
            {48.63144439,	48.62829209,	48.62620801,	48.62480231,	48.62386127,	48.62322942,	48.62279814,	48.62250868,	48.62231101,	48.62217621,	48.62208483,	48.62202273,	48.62198040,	48.62195162,	48.62193202,	48.62191866,	48.62190956,	48.62190336,	48.62189914,	48.62189627,	48.62189431,	48.62189297,	48.62189206,	48.62189144,	48.62189102},
            {39.48760977,	39.48523502,	39.48366857,	39.48261397,	39.48190902,	39.48143619,	39.48111370,	39.48089737,	39.48074970,	39.48064902,	39.48058078,	39.48053441,	39.48050281,	39.48048133,	39.48046670,	39.48045672,	39.48044993,	39.48044531,	39.48044216,	39.48044001,	39.48043855,	39.48043755,	39.48043687,	39.48043641,	39.48043609},
            {31.72850230,	31.72682691,	31.72572681,	31.72498893,	31.72449710,	31.72416791,	31.72394373,	31.72379350,	31.72369104,	31.72362122,	31.72357391,	31.72354177,	31.72351987,	31.72350499,	31.72349484,	31.72348793,	31.72348323,	31.72348002,	31.72347784,	31.72347635,	31.72347534,	31.72347465,	31.72347418,	31.72347386,	31.72347364},
            {25.34124972,	25.34018884,	25.33949903,	25.33904007,	25.33873607,	25.33853353,	25.33839606,	25.33830416,	25.33824158,	25.33819899,	25.33817015,	25.33815057,	25.33813723,	25.33812817,	25.33812200,	25.33811779,	25.33811493,	25.33811298,	25.33811165,	25.33811075,	25.33811013,	25.33810971,	25.33810942,	25.33810923,	25.33810909},
            {20.08133146,	20.08081477,	20.08048869,	20.08027718,	20.08013989,	20.08004982,	20.07998936,	20.07994928,	20.07992213,	20.07990373,	20.07989131,	20.07988289,	20.07987716,	20.07987327,	20.07987062,	20.07986882,	20.07986759,	20.07986676,	20.07986619,	20.07986580,	20.07986554,	20.07986536,	20.07986524,	20.07986515,	20.07986510},
            {15.76350242,	15.76346781,	15.76346412,	15.76347202,	15.76348261,	15.76349231,	15.76350020,	15.76350609,	15.76351040,	15.76351347,	15.76351562,	15.76351710,	15.76351813,	15.76351884,	15.76351932,	15.76351965,	15.76351987,	15.76352003,	15.76352013,	15.76352021,	15.76352025,	15.76352029,	15.76352031,	15.76352033,	15.76352034},
            {12.23546775,	12.23585697,	12.23613672,	12.23633755,	12.23647817,	12.23657561,	12.23664359,	12.23668992,	12.23672189,	12.23674384,	12.23675880,	12.23676900,	12.23677597,	12.23678071,	12.23678395,	12.23678615,	12.23678765,	12.23678868,	12.23678938,	12.23678985,	12.23679018,	12.23679040,	12.23679055,	12.23679065,	12.23679072},
            {9.39140959,	9.39216305,	9.39268627,	9.39305276,	9.39330502,	9.39347777,	9.39359734,	9.39367837,	9.39373407,	9.39377223,	9.39379818,	9.39381586,	9.39382792,	9.39383613,	9.39384173,	9.39384555,	9.39384815,	9.39384992,	9.39385113,	9.39385195,	9.39385251,	9.39385289,	9.39385315,	9.39385333,	9.39385345},
            {7.11514659,	7.11620643,	7.11693423,	7.11743982,	7.11778577,	7.11802171,	7.11818454,	7.11829468,	7.11837028,	7.11842203,	7.11845721,	7.11848115,	7.11849749,	7.11850860,	7.11851618,	7.11852135,	7.11852487,	7.11852726,	7.11852890,	7.11853001,	7.11853077,	7.11853128,	7.11853163,	7.11853187,	7.11853204},
            {5.32416271,	5.32547146,	5.32636521,	5.32698350,	5.32740530,	5.32769238,	5.32789021,	5.32802388,	5.32811559,	5.32817832,	5.32822095,	5.32824996,	5.32826975,	5.32828322,	5.32829240,	5.32829865,	5.32830291,	5.32830582,	5.32830780,	5.32830914,	5.32831006,	5.32831069,	5.32831111,	5.32831140,	5.32831160},
            {3.93575300,	3.93725718,	3.93828093,	3.93898740,	3.93946849,	3.93979550,	3.94002065,	3.94017269,	3.94027695,	3.94034826,	3.94039670,	3.94042966,	3.94045215,	3.94046745,	3.94047788,	3.94048498,	3.94048983,	3.94049312,	3.94049537,	3.94049690,	3.94049794,	3.94049865,	3.94049914,	3.94049947,	3.94049969},
            {2.87551416,	2.87716657,	2.87828870,	2.87906177,	2.87958758,	2.87994469,	2.88019042,	2.88035629,	2.88047001,	2.88054777,	2.88060058,	2.88063651,	2.88066103,	2.88067770,	2.88068907,	2.88069682,	2.88070210,	2.88070569,	2.88070814,	2.88070981,	2.88071095,	2.88071172,	2.88071225,	2.88071261,	2.88071285},
            {2.07797288,	2.07973408,	2.08092818,	2.08174987,	2.08230827,	2.08268729,	2.08294800,	2.08312393,	2.08324452,	2.08332696,	2.08338295,	2.08342105,	2.08344704,	2.08346472,	2.08347677,	2.08348498,	2.08349057,	2.08349438,	2.08349698,	2.08349875,	2.08349995,	2.08350077,	2.08350133,	2.08350171,	2.08350197},
            {1.48718413,	1.48902268,	1.49026777,	1.49112381,	1.49170521,	1.49209967,	1.49237092,	1.49255393,	1.49267934,	1.49276509,	1.49282331,	1.49286293,	1.49288995,	1.49290833,	1.49292086,	1.49292940,	1.49293521,	1.49293918,	1.49294188,	1.49294371,	1.49294497,	1.49294582,	1.49294640,	1.49294680,	1.49294707},
            {1.05493283,	1.05682501,	1.05810531,	1.05898501,	1.05958221,	1.05998726,	1.06026574,	1.06045359,	1.06058231,	1.06067031,	1.06073007,	1.06077072,	1.06079845,	1.06081731,	1.06083017,	1.06083893,	1.06084490,	1.06084897,	1.06085174,	1.06085362,	1.06085491,	1.06085579,	1.06085638,	1.06085679,	1.06085707},
            {0.74238732,	0.74431590,	0.74561999,	0.74651562,	0.74712343,	0.74753559,	0.74781891,	0.74801000,	0.74814094,	0.74823045,	0.74829122,	0.74833257,	0.74836078,	0.74837996,	0.74839304,	0.74840195,	0.74840802,	0.74841215,	0.74841497,	0.74841689,	0.74841820,	0.74841909,	0.74841969,	0.74842011,	0.74842039},
            {0.51843438,	0.52038719,	0.52170704,	0.52261318,	0.52322797,	0.52364480,	0.52393129,	0.52412451,	0.52425689,	0.52434739,	0.52440883,	0.52445064,	0.52447915,	0.52449855,	0.52451177,	0.52452077,	0.52452691,	0.52453109,	0.52453394,	0.52453588,	0.52453720,	0.52453810,	0.52453871,	0.52453913,	0.52453942},
            {0.35935224,	0.36132085,	0.36265091,	0.36356383,	0.36418312,	0.36460294,	0.36489146,	0.36508604,	0.36521936,	0.36531048,	0.36537235,	0.36541445,	0.36544316,	0.36546269,	0.36547600,	0.36548507,	0.36549125,	0.36549546,	0.36549833,	0.36550028,	0.36550161,	0.36550252,	0.36550314,	0.36550356,	0.36550384},
            {0.24730597,	0.24928471,	0.25062126,	0.25153848,	0.25216060,	0.25258230,	0.25287210,	0.25306754,	0.25320143,	0.25329295,	0.25335509,	0.25339737,	0.25342620,	0.25344581,	0.25345918,	0.25346829,	0.25347450,	0.25347872,	0.25348160,	0.25348357,	0.25348490,	0.25348581,	0.25348643,	0.25348686,	0.25348714},
            {0.16901387,	0.17099905,	0.17233971,	0.17325962,	0.17388350,	0.17430638,	0.17459697,	0.17479294,	0.17492719,	0.17501896,	0.17508126,	0.17512365,	0.17515256,	0.17517222,	0.17518563,	0.17519476,	0.17520099,	0.17520522,	0.17520811,	0.17521008,	0.17521142,	0.17521233,	0.17521295,	0.17521338,	0.17521367},
            {0.11464723,	0.11663652,	0.11797977,	0.11890138,	0.11952638,	0.11994999,	0.12024108,	0.12043737,	0.12057185,	0.12066377,	0.12072618,	0.12076863,	0.12079759,	0.12081729,	0.12083072,	0.12083987,	0.12084610,	0.12085034,	0.12085323,	0.12085521,	0.12085655,	0.12085746,	0.12085809,	0.12085851,	0.12085880},
            {0.07705826,	0.07905021,	0.08039514,	0.08131783,	0.08194354,	0.08236762,	0.08265902,	0.08285552,	0.08299014,	0.08308216,	0.08314463,	0.08318713,	0.08321612,	0.08323584,	0.08324928,	0.08325844,	0.08326468,	0.08326893,	0.08327182,	0.08327380,	0.08327514,	0.08327605,	0.08327668,	0.08327710,	0.08327739},
            {0.05113544,	0.05312916,	0.05447519,	0.05539859,	0.05602477,	0.05644915,	0.05674076,	0.05693740,	0.05707211,	0.05716419,	0.05722671,	0.05726924,	0.05729825,	0.05731798,	0.05733143,	0.05734059,	0.05734683,	0.05735109,	0.05735398,	0.05735596,	0.05735730,	0.05735822,	0.05735884,	0.05735927,	0.05735956},
            {0.03328042,	0.03527533,	0.03662211,	0.03754600,	0.03817249,	0.03859708,	0.03888883,	0.03908556,	0.03922033,	0.03931245,	0.03937500,	0.03941755,	0.03944657,	0.03946631,	0.03947977,	0.03948893,	0.03949518,	0.03949943,	0.03950233,	0.03950431,	0.03950565,	0.03950657,	0.03950719,	0.03950762,	0.03950791},
            {0.02098640,	0.02298214,	0.02432944,	0.02525366,	0.02588037,	0.02630510,	0.02659695,	0.02679374,	0.02692856,	0.02702071,	0.02708328,	0.02712584,	0.02715487,	0.02717462,	0.02718808,	0.02719725,	0.02720350,	0.02720775,	0.02721065,	0.02721263,	0.02721397,	0.02721489,	0.02721551,	0.02721594,	0.02721623}
            };
        private static double[,] bc0TableL34A = {
            {5.35048199,	5.35099783,	5.35136415,	5.35162367,	5.35180337,	5.35192684,	5.35201247,	5.35207056,	5.35211052,	5.35213791,	5.35215654,	5.35216923,	5.35217790,	5.35218379,	5.35218782,	5.35219056,	5.35219242,	5.35219370,	5.35219456,	5.35219515,	5.35219555,	5.35219583,	5.35219602,	5.35219614,	5.35219623},
            {4.11742670,	4.11787905,	4.11819988,	4.11842701,	4.11858422,	4.11869221,	4.11876708,	4.11881787,	4.11885280,	4.11887675,	4.11889303,	4.11890413,	4.11891170,	4.11891686,	4.11892037,	4.11892277,	4.11892440,	4.11892551,	4.11892627,	4.11892678,	4.11892714,	4.11892738,	4.11892754,	4.11892765,	4.11892773},
            {3.10755396,	3.10795442,	3.10823796,	3.10843847,	3.10857717,	3.10867239,	3.10873839,	3.10878316,	3.10881395,	3.10883505,	3.10884940,	3.10885918,	3.10886585,	3.10887039,	3.10887349,	3.10887560,	3.10887704,	3.10887802,	3.10887869,	3.10887914,	3.10887945,	3.10887966,	3.10887981,	3.10887990,	3.10887997},
            {2.31283599,	2.31319431,	2.31344748,	2.31362629,	2.31374987,	2.31383467,	2.31389343,	2.31393327,	2.31396067,	2.31397944,	2.31399221,	2.31400091,	2.31400685,	2.31401089,	2.31401364,	2.31401552,	2.31401680,	2.31401767,	2.31401827,	2.31401867,	2.31401895,	2.31401913,	2.31401926,	2.31401935,	2.31401941},
            {1.69346048,	1.69378319,	1.69401069,	1.69417114,	1.69428193,	1.69435791,	1.69441054,	1.69444622,	1.69447075,	1.69448756,	1.69449899,	1.69450677,	1.69451209,	1.69451570,	1.69451817,	1.69451985,	1.69452099,	1.69452177,	1.69452231,	1.69452267,	1.69452291,	1.69452308,	1.69452320,	1.69452328,	1.69452333},
            {1.21747869,	1.21776979,	1.21797454,	1.21811876,	1.21821825,	1.21828645,	1.21833367,	1.21836567,	1.21838767,	1.21840275,	1.21841299,	1.21841998,	1.21842474,	1.21842798,	1.21843019,	1.21843170,	1.21843273,	1.21843342,	1.21843390,	1.21843423,	1.21843445,	1.21843460,	1.21843470,	1.21843477,	1.21843482},
            {0.85754154,	0.85780321,	0.85798690,	0.85811613,	0.85820522,	0.85826625,	0.85830850,	0.85833712,	0.85835680,	0.85837028,	0.85837944,	0.85838568,	0.85838994,	0.85839284,	0.85839482,	0.85839617,	0.85839708,	0.85839771,	0.85839813,	0.85839842,	0.85839862,	0.85839876,	0.85839885,	0.85839891,	0.85839895},
            {0.59206928,	0.59230290,	0.59246666,	0.59258176,	0.59266106,	0.59271537,	0.59275295,	0.59277841,	0.59279591,	0.59280790,	0.59281605,	0.59282160,	0.59282539,	0.59282796,	0.59282972,	0.59283092,	0.59283174,	0.59283229,	0.59283267,	0.59283293,	0.59283310,	0.59283322,	0.59283331,	0.59283336,	0.59283340},
            {0.39982582,	0.40003245,	0.40017715,	0.40027880,	0.40034881,	0.40039675,	0.40042992,	0.40045239,	0.40046783,	0.40047841,	0.40048560,	0.40049050,	0.40049384,	0.40049612,	0.40049767,	0.40049872,	0.40049944,	0.40049993,	0.40050027,	0.40050050,	0.40050065,	0.40050076,	0.40050083,	0.40050088,	0.40050091},
            {0.26442494,	0.26460604,	0.26473283,	0.26482189,	0.26488324,	0.26492524,	0.26495430,	0.26497399,	0.26498752,	0.26499679,	0.26500309,	0.26500738,	0.26501031,	0.26501230,	0.26501366,	0.26501458,	0.26501521,	0.26501564,	0.26501594,	0.26501614,	0.26501627,	0.26501637,	0.26501643,	0.26501647,	0.26501650},
            {0.17138173,	0.17153936,	0.17164977,	0.17172736,	0.17178081,	0.17181742,	0.17184275,	0.17185992,	0.17187171,	0.17187979,	0.17188529,	0.17188903,	0.17189158,	0.17189332,	0.17189450,	0.17189531,	0.17189586,	0.17189624,	0.17189649,	0.17189667,	0.17189678,	0.17189686,	0.17189692,	0.17189696,	0.17189698},
            {0.10896671,	0.10910346,	0.10919937,	0.10926683,	0.10931333,	0.10934519,	0.10936725,	0.10938219,	0.10939246,	0.10939950,	0.10940429,	0.10940755,	0.10940977,	0.10941129,	0.10941232,	0.10941302,	0.10941350,	0.10941383,	0.10941405,	0.10941420,	0.10941430,	0.10941437,	0.10941442,	0.10941446,	0.10941448},
            {0.06806322,	0.06818207,	0.06826558,	0.06832439,	0.06836497,	0.06839280,	0.06841207,	0.06842513,	0.06843411,	0.06844026,	0.06844444,	0.06844729,	0.06844924,	0.06845056,	0.06845146,	0.06845208,	0.06845250,	0.06845278,	0.06845298,	0.06845311,	0.06845320,	0.06845326,	0.06845330,	0.06845333,	0.06845335},
            {0.04186243,	0.04196645,	0.04203973,	0.04209143,	0.04212714,	0.04215164,	0.04216862,	0.04218014,	0.04218805,	0.04219348,	0.04219717,	0.04219968,	0.04220140,	0.04220257,	0.04220336,	0.04220391,	0.04220428,	0.04220453,	0.04220470,	0.04220482,	0.04220490,	0.04220495,	0.04220499,	0.04220501,	0.04220503},
            {0.02538310,	0.02547523,	0.02554031,	0.02558632,	0.02561815,	0.02564000,	0.02565516,	0.02566544,	0.02567251,	0.02567735,	0.02568065,	0.02568290,	0.02568443,	0.02568547,	0.02568618,	0.02568667,	0.02568700,	0.02568722,	0.02568738,	0.02568748,	0.02568755,	0.02568760,	0.02568763,	0.02568766,	0.02568767},
            {0.01518636,	0.01526921,	0.01532791,	0.01536949,	0.01539829,	0.01541809,	0.01543183,	0.01544115,	0.01544756,	0.01545196,	0.01545495,	0.01545699,	0.01545838,	0.01545933,	0.01545997,	0.01546041,	0.01546071,	0.01546092,	0.01546106,	0.01546115,	0.01546122,	0.01546126,	0.01546129,	0.01546131,	0.01546132},
            {0.00897949,	0.00905525,	0.00910909,	0.00914730,	0.00917380,	0.00919203,	0.00920469,	0.00921328,	0.00921920,	0.00922325,	0.00922601,	0.00922789,	0.00922918,	0.00923005,	0.00923064,	0.00923105,	0.00923133,	0.00923152,	0.00923164,	0.00923173,	0.00923179,	0.00923183,	0.00923186,	0.00923188,	0.00923189},
            {0.00528201,	0.00535246,	0.00540267,	0.00543836,	0.00546314,	0.00548020,	0.00549206,	0.00550011,	0.00550565,	0.00550945,	0.00551203,	0.00551380,	0.00551500,	0.00551582,	0.00551638,	0.00551676,	0.00551702,	0.00551719,	0.00551731,	0.00551740,	0.00551745,	0.00551749,	0.00551751,	0.00551753,	0.00551754},
            {0.00312717,	0.00319373,	0.00324126,	0.00327511,	0.00329863,	0.00331484,	0.00332611,	0.00333376,	0.00333903,	0.00334264,	0.00334510,	0.00334678,	0.00334792,	0.00334870,	0.00334923,	0.00334959,	0.00334984,	0.00335001,	0.00335012,	0.00335020,	0.00335025,	0.00335029,	0.00335031,	0.00335033,	0.00335034},
            {0.00188747,	0.00195122,	0.00199683,	0.00202935,	0.00205197,	0.00206757,	0.00207841,	0.00208577,	0.00209085,	0.00209433,	0.00209669,	0.00209831,	0.00209941,	0.00210016,	0.00210067,	0.00210102,	0.00210126,	0.00210142,	0.00210153,	0.00210161,	0.00210166,	0.00210169,	0.00210172,	0.00210173,	0.00210174},
            {0.00117146,	0.00123322,	0.00127747,	0.00130904,	0.00133102,	0.00134618,	0.00135672,	0.00136388,	0.00136882,	0.00137220,	0.00137450,	0.00137607,	0.00137715,	0.00137788,	0.00137837,	0.00137871,	0.00137894,	0.00137910,	0.00137921,	0.00137928,	0.00137933,	0.00137937,	0.00137939,	0.00137940,	0.00137942},
            {0.00074824,	0.00080859,	0.00085188,	0.00088279,	0.00090432,	0.00091917,	0.00092950,	0.00093652,	0.00094135,	0.00094467,	0.00094693,	0.00094847,	0.00094952,	0.00095024,	0.00095072,	0.00095106,	0.00095128,	0.00095144,	0.00095154,	0.00095161,	0.00095166,	0.00095170,	0.00095172,	0.00095173,	0.00095175},
            {0.00048772,	0.00054708,	0.00058970,	0.00062015,	0.00064137,	0.00065600,	0.00066618,	0.00067311,	0.00067787,	0.00068115,	0.00068337,	0.00068489,	0.00068593,	0.00068663,	0.00068711,	0.00068744,	0.00068766,	0.00068782,	0.00068792,	0.00068799,	0.00068804,	0.00068807,	0.00068809,	0.00068811,	0.00068812},
            {0.00031875,	0.00037743,	0.00041959,	0.00044971,	0.00047071,	0.00048519,	0.00049527,	0.00050212,	0.00050685,	0.00051008,	0.00051229,	0.00051379,	0.00051482,	0.00051552,	0.00051599,	0.00051632,	0.00051654,	0.00051669,	0.00051679,	0.00051686,	0.00051691,	0.00051694,	0.00051696,	0.00051698,	0.00051699},
            {0.00020284,	0.00026105,	0.00030288,	0.00033278,	0.00035362,	0.00036800,	0.00037801,	0.00038481,	0.00038950,	0.00039272,	0.00039491,	0.00039640,	0.00039742,	0.00039811,	0.00039858,	0.00039891,	0.00039913,	0.00039928,	0.00039938,	0.00039945,	0.00039949,	0.00039953,	0.00039955,	0.00039956,	0.00039957}
            };
        // holesize = 9-1/2", 25 x 25 table
        private static double[,] bc1TableH12P = {
            {102.1827566,	102.1714782,	102.1639302,	102.1603353,	102.1591269,	102.1590137,	102.1593055,	102.1596829,	102.1600285,	102.1603063,	102.1605144,	102.160665,	102.160772,	102.1608468,	102.1608986,	102.1609344,	102.160959,	102.1609758,	102.1609873,	102.1609952,	102.1610005,	102.1610042,	102.1610067,	102.1610084,	102.1610095},
            {84.2392409,	84.23933328,	84.23869042,	84.23906039,	84.24007121,	84.24121858,	84.2422558,	84.24307867,	84.24370239,	84.24415754,	84.24448012,	84.24470592,	84.24486291,	84.24497105,	84.24504541,	84.24509638,	84.24513124,	84.24515505,	84.2451713,	84.24518239,	84.24518995,	84.2451951,	84.24519861,	84.24520101,	84.24520264},
            {69.05495597,	69.06422311,	69.06951245,	69.07348819,	69.07662819,	69.07904604,	69.08086806,	69.08217765,	69.08311448,	69.08377399,	69.08423081,	69.08454583,	69.0847627,	69.0849111,	69.08501271,	69.08508214,	69.08512953,	69.08516185,	69.0851839,	69.08519892,	69.08520917,	69.08521615,	69.0852209,	69.08522414,	69.08522635},
            {56.56860511,	56.58503629,	56.59516073,	56.602183,	56.60717921,	56.61073475,	56.61327541,	56.61503869,	56.61627144,	56.61712607,	56.61771203,	56.61811335,	56.61838834,	56.61857594,	56.6187041,	56.61879157,	56.6188512,	56.61889185,	56.61891956,	56.61893844,	56.6189513,	56.61896007,	56.61896604,	56.61897011,	56.61897289},
            {46.25942956,	46.28142848,	46.29542721,	46.30494896,	46.31149783,	46.31602012,	46.31917918,	46.32133671,	46.3228285,	46.32385486,	46.32455491,	46.32503268,	46.32535927,	46.3255817,	46.3257335,	46.32583701,	46.32590755,	46.3259556,	46.32598836,	46.32601068,	46.32602588,	46.32603624,	46.3260433,	46.32604811,	46.32605139},
            {37.72826259,	37.75464236,	37.7717704,	37.783352,	37.79120162,	37.79654469,	37.80023438,	37.80273298,	37.80445022,	37.80562673,	37.80642684,	37.80697181,	37.80734383,	37.80759696,	37.8077696,	37.80788727,	37.80796743,	37.80802204,	37.80805925,	37.8080846,	37.80810188,	37.80811365,	37.80812166,	37.80812712,	37.80813085},
            {30.64467599,	30.67459242,	30.69430347,	30.70761553,	30.7165741,	30.72262538,	30.72677732,	30.72957524,	30.73149142,	30.73280093,	30.73368994,	30.73429474,	30.73470724,	30.73498777,	30.73517901,	30.73530933,	30.7353981,	30.73545856,	30.73549976,	30.73552782,	30.73554694,	30.73555997,	30.73556884,	30.73557489,	30.73557901},
            {24.78209932,	24.81493991,	24.8368269,	24.85162001,	24.86154074,	24.86821348,	24.87277471,	24.87583948,	24.87793392,	24.87936306,	24.88033224,	24.88099108,	24.88144021,	24.88174554,	24.88195364,	24.88209543,	24.88219199,	24.88225775,	24.88230257,	24.88233309,	24.88235388,	24.88236805,	24.8823777,	24.88238428,	24.88238876},
            {19.90691881,	19.94228433,	19.96607584,	19.98218282,	19.99296764,	20.0002043,	20.00514001,	20.00845049,	20.01070983,	20.01225001,	20.01329377,	20.01400298,	20.01448629,	20.01481479,	20.01503863,	20.01519113,	20.01529499,	20.01536571,	20.0154139,	20.01544673,	20.01546909,	20.01548432,	20.0154947,	20.01550177,	20.01550659},
            {15.87019991,	15.90782722,	15.9333357,	15.95063848,	15.96221737,	15.9699766,	15.97526171,	15.97880262,	15.98121722,	15.98286223,	15.98397655,	15.98473346,	15.98524918,	15.98559965,	15.98583844,	15.98600112,	15.98611189,	15.98618733,	15.98623873,	15.98627374,	15.98629759,	15.98631384,	15.98632491,	15.98633245,	15.98633759},
            {12.53640056,	12.5761207,	12.60321545,	12.62162809,	12.63394847,	12.64219849,	12.6478133,	12.65157247,	12.65413451,	12.65587926,	12.65706081,	12.65786324,	12.65840989,	12.65878133,	12.65903441,	12.6592068,	12.6593242,	12.65940413,	12.6594586,	12.6594957,	12.65952098,	12.6595382,	12.65954993,	12.65955792,	12.65956336},
            {9.795629708,	9.83732129,	9.865897586,	9.885346474,	9.898360753,	9.907071371,	9.912996386,	9.916961339,	9.919662618,	9.921501673,	9.92274684,	9.923592344,	9.924168288,	9.924559613,	9.924826223,	9.925007826,	9.925131489,	9.925215696,	9.925273073,	9.92531215,	9.925338774,	9.925356912,	9.925369268,	9.925377687,	9.925383422},
            {7.558840925,	7.602389262,	7.632342089,	7.652749387,	7.666404754,	7.675540994,	7.681752836,	7.685908174,	7.688738336,	7.69066472,	7.691968812,	7.692854232,	7.693457319,	7.693867066,	7.694146217,	7.694336358,	7.694465831,	7.694553995,	7.694614067,	7.694654979,	7.694682854,	7.694701844,	7.69471478,	7.694723594,	7.694729598},
            {5.753440908,	5.798708045,	5.829914099,	5.851187261,	5.865419605,	5.874938148,	5.881407347,	5.885733403,	5.888679095,	5.890683742,	5.892040634,	5.892961818,	5.893589225,	5.894015476,	5.894305861,	5.89450365,	5.89463833,	5.894730037,	5.894792524,	5.89483508,	5.894864075,	5.894883828,	5.894897284,	5.894906452,	5.894912698},
            {4.313145234,	4.359961208,	4.392276208,	4.414307996,	4.42904288,	4.438893177,	4.445585169,	4.450058781,	4.453104219,	4.455176389,	4.456578814,	4.457530828,	4.458179194,	4.458619667,	4.458919732,	4.459124111,	4.459263276,	4.459358037,	4.459422604,	4.459466576,	4.459496537,	4.459516946,	4.459530851,	4.459540323,	4.459546777},
            {3.181051381,	3.229215254,	3.262477326,	3.285149623,	3.300305631,	3.31043253,	3.31730963,	3.321905543,	3.32503352,	3.327161499,	3.328601528,	3.329578991,	3.330244652,	3.330696856,	3.331004906,	3.331214719,	3.331357582,	3.331454861,	3.331521143,	3.331566283,	3.331597039,	3.331617991,	3.331632264,	3.331641988,	3.331648613},
            {2.304646204,	2.35394061,	2.387982076,	2.411174902,	2.426670154,	2.437018493,	2.444043133,	2.448736221,	2.451929636,	2.454101795,	2.455571561,	2.456569133,	2.457248454,	2.457709922,	2.458024274,	2.458238376,	2.458384158,	2.458483423,	2.458551059,	2.45859712,	2.458628504,	2.458649883,	2.458664448,	2.458674371,	2.458681131},
            {1.637014421,	1.687222828,	1.721882662,	1.74548301,	1.761241264,	1.771760051,	1.778897662,	1.783664878,	1.78690808,	1.78911379,	1.790606108,	1.791618919,	1.792308583,	1.792777062,	1.793096184,	1.793313531,	1.793461521,	1.793562289,	1.793630948,	1.793677707,	1.793709565,	1.793731268,	1.793746053,	1.793756125,	1.793762988},
            {1.136106162,	1.187029958,	1.222164948,	1.246074141,	1.262029614,	1.272675196,	1.279896348,	1.284718145,	1.287997892,	1.290228174,	1.291736985,	1.292760927,	1.293458143,	1.293931738,	1.294254338,	1.294474051,	1.294623651,	1.294725515,	1.29479492,	1.294842187,	1.294874391,	1.294896329,	1.294911275,	1.294921457,	1.294928394},
            {0.765244452,	0.816712636,	0.852202624,	0.876339238,	0.892438265,	0.903175316,	0.910456325,	0.915317032,	0.918622737,	0.920870428,	0.922390903,	0.923422708,	0.924125252,	0.924602455,	0.924927507,	0.925148888,	0.925299623,	0.925402258,	0.925472189,	0.925519813,	0.925552262,	0.925574366,	0.925589425,	0.925599684,	0.925606673},
            {0.493877129,	0.545748349,	0.581496247,	0.60579551,	0.621995878,	0.632796832,	0.640119324,	0.645006833,	0.64833034,	0.650589933,	0.652118364,	0.653155523,	0.653861692,	0.654341348,	0.654668066,	0.65489058,	0.655042085,	0.655145244,	0.655215532,	0.655263399,	0.655296013,	0.65531823,	0.655333366,	0.655343677,	0.655350702},
            {0.297736439,	0.349897941,	0.385828045,	0.410240291,	0.426510035,	0.437354213,	0.444704498,	0.449609835,	0.452945119,	0.455212555,	0.456746215,	0.457786885,	0.45849543,	0.45897669,	0.459304499,	0.459527753,	0.459679761,	0.459783263,	0.459853784,	0.45990181,	0.459934531,	0.459956822,	0.459972008,	0.459982354,	0.459989402},
            {0.157748889,	0.210114738,	0.246170729,	0.270659707,	0.286975849,	0.29784856,	0.305216997,	0.310133882,	0.313476749,	0.315749211,	0.31728621,	0.318329119,	0.319039174,	0.319521455,	0.319849956,	0.32007368,	0.320226008,	0.320329727,	0.320400395,	0.320448522,	0.320481312,	0.32050365,	0.320518867,	0.320529235,	0.320536297},
            {0.058963376,	0.111471064,	0.147612994,	0.172153527,	0.188500388,	0.199391748,	0.206771923,	0.211696211,	0.215043908,	0.217319556,	0.218858666,	0.219902985,	0.220613991,	0.221096913,	0.221425848,	0.221649867,	0.221802396,	0.221906251,	0.221977012,	0.222025202,	0.222058035,	0.222080402,	0.222095639,	0.22210602,	0.222113092},
            {-0.010142299,	0.042463362,	0.07866387,	0.103239091,	0.119606364,	0.130509979,	0.137897793,	0.142826864,	0.146177662,	0.148455347,	0.149995801,	0.151041018,	0.151752627,	0.152235955,	0.152565165,	0.152789372,	0.152942026,	0.153045968,	0.153116788,	0.153165017,	0.153197878,	0.153220263,	0.153235513,	0.153245903,	0.153252981}
            };
        private static double[,] bc1TableH12A = {
            {13.75175189,	13.74989051,	13.74974196,	13.75015843,	13.75065149,	13.75106668,	13.75138356,	13.75160954,	13.75176931,	13.75188058,	13.75195701,	13.75200938,	13.75204528,	13.75206976,	13.75208649,	13.75209790,	13.75210568,	13.75211099,	13.75211460,	13.75211706,	13.75211874,	13.75211989,	13.75212067,	13.75212120,	13.75212156},
            {11.09669763,	11.09446913,	11.09368559,	11.09350810,	11.09353902,	11.09361934,	11.09369801,	11.09376028,	11.09380668,	11.09383998,	11.09386325,	11.09387938,	11.09389050,	11.09389813,	11.09390335,	11.09390693,	11.09390936,	11.09391103,	11.09391216,	11.09391294,	11.09391346,	11.09391382,	11.09391407,	11.09391423,	11.09391435},
            {8.86554698,	8.86322800,	8.86206644,	8.86148966,	8.86119329,	8.86102959,	8.86093161,	8.86087111,	8.86083188,	8.86080598,	8.86078877,	8.86077722,	8.86076942,	8.86076414,	8.86076056,	8.86075812,	8.86075647,	8.86075534,	8.86075457,	8.86075405,	8.86075370,	8.86075345,	8.86075329,	8.86075318,	8.86075310},
            {7.04759563,	7.04532484,	7.04394714,	7.04310655,	7.04258260,	7.04224478,	7.04201881,	7.04186854,	7.04176630,	7.04169666,	7.04164947,	7.04161739,	7.04159551,	7.04158064,	7.04157051,	7.04156360,	7.04155890,	7.04155570,	7.04155351,	7.04155202,	7.04155101,	7.04155032,	7.04154985,	7.04154953,	7.04154931},
            {5.56520704,	5.56304878,	5.56155251,	5.56053706,	5.55985402,	5.55939145,	5.55907255,	5.55885653,	5.55870792,	5.55860598,	5.55853659,	5.55848929,	5.55845698,	5.55843498,	5.55841998,	5.55840975,	5.55840278,	5.55839803,	5.55839480,	5.55839259,	5.55839109,	5.55839007,	5.55838937,	5.55838889,	5.55838857},
            {4.35846856,	4.35646264,	4.35491649,	4.35379140,	4.35300068,	4.35245096,	4.35206606,	4.35180290,	4.35162083,	4.35149551,	4.35141001,	4.35135164,	4.35131173,	4.35128455,	4.35126600,	4.35125335,	4.35124473,	4.35123885,	4.35123485,	4.35123212,	4.35123026,	4.35122900,	4.35122813,	4.35122754,	4.35122714},
            {3.37799203,	3.37615940,	3.37460875,	3.37341923,	3.37255726,	3.37194740,	3.37151599,	3.37121922,	3.37101313,	3.37087094,	3.37077378,	3.37070739,	3.37066197,	3.37063102,	3.37060989,	3.37059548,	3.37058565,	3.37057896,	3.37057440,	3.37057129,	3.37056917,	3.37056773,	3.37056675,	3.37056608,	3.37056562},
            {2.58927047,	2.58762159,	2.58609737,	2.58487579,	2.58396921,	2.58331917,	2.58285576,	2.58253549,	2.58231245,	2.58215829,	2.58205282,	2.58198070,	2.58193134,	2.58189769,	2.58187471,	2.58185903,	2.58184835,	2.58184107,	2.58183610,	2.58183272,	2.58183042,	2.58182885,	2.58182778,	2.58182705,	2.58182655},
            {1.95691519,	1.95545338,	1.95397501,	1.95274289,	1.95180982,	1.95113330,	1.95064791,	1.95031116,	1.95007608,	1.94991335,	1.94980192,	1.94972566,	1.94967345,	1.94963784,	1.94961352,	1.94959693,	1.94958562,	1.94957792,	1.94957266,	1.94956908,	1.94956664,	1.94956498,	1.94956385,	1.94956307,	1.94956255},
            {1.45688512,	1.45560442,	1.45418056,	1.45295013,	1.45200157,	1.45130720,	1.45080622,	1.45045751,	1.45021358,	1.45004450,	1.44992861,	1.44984927,	1.44979492,	1.44975785,	1.44973252,	1.44971524,	1.44970346,	1.44969544,	1.44968996,	1.44968623,	1.44968369,	1.44968196,	1.44968078,	1.44967998,	1.44967943},
            {1.06667554,	1.06556093,	1.06419072,	1.06296612,	1.06200702,	1.06129904,	1.06078581,	1.06042753,	1.06017646,	1.06000223,	1.05988273,	1.05980088,	1.05974478,	1.05970652,	1.05968037,	1.05966253,	1.05965037,	1.05964208,	1.05963643,	1.05963257,	1.05962995,	1.05962816,	1.05962694,	1.05962611,	1.05962555},
            {0.76697734,	0.76600533,	0.76467984,	0.76345873,	0.76248926,	0.76176853,	0.76124396,	0.76087690,	0.76061929,	0.76044035,	0.76031754,	0.76023338,	0.76017570,	0.76013634,	0.76010944,	0.76009109,	0.76007858,	0.76007005,	0.76006423,	0.76006027,	0.76005757,	0.76005573,	0.76005447,	0.76005362,	0.76005304},
            {0.54114801,	0.54028849,	0.53899310,	0.53776868,	0.53678576,	0.53605091,	0.53551437,	0.53513822,	0.53487393,	0.53469021,	0.53456406,	0.53447759,	0.53441830,	0.53437785,	0.53435020,	0.53433133,	0.53431847,	0.53430970,	0.53430372,	0.53429964,	0.53429687,	0.53429498,	0.53429369,	0.53429281,	0.53429221},
            {0.37481164,	0.37403120,	0.37274858,	0.37151201,	0.37051114,	0.36975979,	0.36920996,	0.36882397,	0.36855254,	0.36836377,	0.36823411,	0.36814520,	0.36808424,	0.36804264,	0.36801421,	0.36799480,	0.36798157,	0.36797255,	0.36796640,	0.36796221,	0.36795935,	0.36795741,	0.36795608,	0.36795518,	0.36795456},
            {0.25507689,	0.25434302,	0.25305636,	0.25179907,	0.25077590,	0.25000577,	0.24944139,	0.24904486,	0.24876587,	0.24857179,	0.24843844,	0.24834701,	0.24828430,	0.24824151,	0.24821226,	0.24819230,	0.24817869,	0.24816941,	0.24816308,	0.24815877,	0.24815583,	0.24815383,	0.24815247,	0.24815154,	0.24815090},
            {0.17105688,	0.17034142,	0.16903691,	0.16775238,	0.16670390,	0.16591362,	0.16533404,	0.16492668,	0.16464000,	0.16444053,	0.16430348,	0.16420949,	0.16414504,	0.16410105,	0.16407098,	0.16405046,	0.16403646,	0.16402693,	0.16402042,	0.16401599,	0.16401297,	0.16401091,	0.16400951,	0.16400856,	0.16400790},
            {0.11356146,	0.11284292,	0.11151121,	0.11019582,	0.10912094,	0.10831039,	0.10771582,	0.10729787,	0.10700374,	0.10679908,	0.10665846,	0.10656202,	0.10649589,	0.10645075,	0.10641990,	0.10639885,	0.10638449,	0.10637470,	0.10636803,	0.10636348,	0.10636038,	0.10635827,	0.10635683,	0.10635585,	0.10635518},
            {0.07517843,	0.07444277,	0.07307926,	0.07173243,	0.07063199,	0.06980227,	0.06919373,	0.06876600,	0.06846501,	0.06825559,	0.06811171,	0.06801304,	0.06794537,	0.06789919,	0.06786763,	0.06784609,	0.06783140,	0.06782138,	0.06781456,	0.06780990,	0.06780673,	0.06780457,	0.06780310,	0.06780210,	0.06780141},
            {0.05010112,	0.04934099,	0.04794511,	0.04656869,	0.04544496,	0.04459810,	0.04397717,	0.04354083,	0.04323383,	0.04302024,	0.04287351,	0.04277289,	0.04270389,	0.04265680,	0.04262461,	0.04260265,	0.04258767,	0.04257745,	0.04257049,	0.04256575,	0.04256252,	0.04256031,	0.04255881,	0.04255779,	0.04255709},
            {0.03403920,	0.03325216,	0.03182601,	0.03042329,	0.02927936,	0.02841780,	0.02778634,	0.02734272,	0.02703064,	0.02681355,	0.02666442,	0.02656216,	0.02649204,	0.02644419,	0.02641148,	0.02638916,	0.02637394,	0.02636356,	0.02635649,	0.02635167,	0.02634838,	0.02634614,	0.02634462,	0.02634358,	0.02634287},
            {0.02399206,	0.02317894,	0.02172613,	0.02030108,	0.01914029,	0.01826661,	0.01762651,	0.01717694,	0.01686072,	0.01664078,	0.01648970,	0.01638611,	0.01631509,	0.01626661,	0.01623348,	0.01621087,	0.01619545,	0.01618494,	0.01617777,	0.01617289,	0.01616957,	0.01616730,	0.01616575,	0.01616470,	0.01616398},
            {0.01788233,	0.01704596,	0.01557088,	0.01412766,	0.01295336,	0.01207003,	0.01142309,	0.01096882,	0.01064935,	0.01042717,	0.01027456,	0.01016992,	0.01009818,	0.01004922,	0.01001576,	0.00999292,	0.00997735,	0.00996673,	0.00995950,	0.00995456,	0.00995120,	0.00994891,	0.00994735,	0.00994629,	0.00994557},
            {0.01425471,	0.01339902,	0.01190620,	0.01044880,	0.00926406,	0.00837331,	0.00772115,	0.00726330,	0.00694135,	0.00671746,	0.00656369,	0.00645826,	0.00638597,	0.00633664,	0.00630293,	0.00627992,	0.00626423,	0.00625354,	0.00624624,	0.00624128,	0.00623789,	0.00623558,	0.00623401,	0.00623294,	0.00623221},
            {0.01211996,	0.01124907,	0.00974269,	0.00827460,	0.00708204,	0.00618578,	0.00552974,	0.00506923,	0.00474544,	0.00452029,	0.00436566,	0.00425964,	0.00418696,	0.00413735,	0.00410345,	0.00408032,	0.00406454,	0.00405379,	0.00404646,	0.00404146,	0.00403806,	0.00403574,	0.00403416,	0.00403308,	0.00403235},
            {0.01084821,	0.00996584,	0.00844942,	0.00697347,	0.00577521,	0.00487494,	0.00421608,	0.00375364,	0.00342852,	0.00320246,	0.00304720,	0.00294077,	0.00286779,	0.00281799,	0.00278396,	0.00276073,	0.00274489,	0.00273409,	0.00272673,	0.00272172,	0.00271830,	0.00271597,	0.00271438,	0.00271330,	0.00271257}
            };
        private static double[,] bc1TableH34P = {
            {101.37325675,	101.27233385,	101.20055368,	101.15482381,	101.12722971,	101.11065162,	101.10042325,	101.09411074,	101.09007324,	101.08745250,	101.08573887,	101.08460385,	101.08384413,	101.08333420,	101.08298972,	101.08275643,	101.08259821,	101.08249076,	101.08241769,	101.08236798,	101.08233415,	101.08231111,	101.08229542,	101.08228474,	101.08227746},
            {83.29093228,	83.22204783,	83.16951666,	83.13491470,	83.11363321,	83.10069448,	83.09264820,	83.08765544,	83.08445007,	83.08236402,	83.08099751,	83.08009127,	83.07948416,	83.07907641,	83.07880085,	83.07861418,	83.07848755,	83.07840155,	83.07834305,	83.07830326,	83.07827617,	83.07825773,	83.07824517,	83.07823662,	83.07823079},
            {67.95784065,	67.91598378,	67.88069785,	67.85663827,	67.84166428,	67.83254494,	67.82689032,	67.82339781,	67.82116633,	67.81972025,	67.81877624,	67.81815182,	67.81773431,	67.81745431,	67.81726525,	67.81713727,	67.81705050,	67.81699159,	67.81695152,	67.81692428,	67.81690573,	67.81689310,	67.81688450,	67.81687865,	67.81687466},
            {55.32323424,	55.30342357,	55.28277323,	55.26796794,	55.25869727,	55.25312001,	55.24973030,	55.24768233,	55.24640052,	55.24558439,	55.24505908,	55.24471533,	55.24448729,	55.24433522,	55.24423296,	55.24416393,	55.24411721,	55.24408554,	55.24406402,	55.24404940,	55.24403945,	55.24403267,	55.24402806,	55.24402492,	55.24402278},
            {44.87392854,	44.87223831,	44.86393903,	44.85711413,	44.85285228,	44.85043297,	44.84908707,	44.84835489,	44.84794412,	44.84770877,	44.84757089,	44.84748750,	44.84743555,	44.84740252,	44.84738109,	44.84736699,	44.84735763,	44.84735135,	44.84734713,	44.84734428,	44.84734235,	44.84734103,	44.84734014,	44.84733954,	44.84733912},
            {36.21652601,	36.22990636,	36.23205958,	36.23208664,	36.23217814,	36.23253110,	36.23299372,	36.23343294,	36.23380117,	36.23408692,	36.23429748,	36.23444864,	36.23455549,	36.23462992,	36.23468149,	36.23471701,	36.23474139,	36.23475807,	36.23476948,	36.23477727,	36.23478259,	36.23478622,	36.23478869,	36.23479037,	36.23479152},
            {29.02952891,	29.05563830,	29.06671444,	29.07264759,	29.07652358,	29.07930374,	29.08135879,	29.08283398,	29.08389337,	29.08464254,	29.08516351,	29.08552385,	29.08577245,	29.08594285,	29.08605963,	29.08613951,	29.08619405,	29.08623126,	29.08625665,	29.08627395,	29.08628575,	29.08629379,	29.08629927,	29.08630300,	29.08630555},
            {23.09605097,	23.13301680,	23.15174156,	23.16276789,	23.16992665,	23.17482304,	23.17827233,	23.18065752,	23.18232548,	23.18348343,	23.18427854,	23.18482379,	23.18519777,	23.18545309,	23.18562760,	23.18574673,	23.18582798,	23.18588337,	23.18592113,	23.18594687,	23.18596440,	23.18597635,	23.18598450,	23.18599004,	23.18599382},
            {18.19028476,	18.23665386,	18.26200428,	18.27745509,	18.28747586,	18.29422357,	18.29889613,	18.30208156,	18.30428564,	18.30580416,	18.30684129,	18.30754991,	18.30803470,	18.30836508,	18.30859064,	18.30874450,	18.30884938,	18.30892084,	18.30896955,	18.30900274,	18.30902536,	18.30904077,	18.30905126,	18.30905842,	18.30906329},
            {14.16946507,	14.22399388,	14.25507023,	14.27434454,	14.28684214,	14.29519495,	14.30092992,	14.30481135,	14.30748220,	14.30931492,	14.31056308,	14.31141418,	14.31199566,	14.31239156,	14.31266168,	14.31284585,	14.31297134,	14.31305684,	14.31311511,	14.31315481,	14.31318186,	14.31320029,	14.31321284,	14.31322140,	14.31322722},
            {10.89980357,	10.96139668,	10.99739282,	11.01994357,	11.03456238,	11.04429016,	11.05093567,	11.05541393,	11.05848523,	11.06058760,	11.06201691,	11.06299035,	11.06365485,	11.06410702,	11.06441540,	11.06462560,	11.06476881,	11.06486636,	11.06493285,	11.06497813,	11.06500899,	11.06503001,	11.06504434,	11.06505409,	11.06506074},
            {8.26790517,	8.33555216,	8.37572102,	8.40103679,	8.41744115,	8.42832482,	8.43573528,	8.44071475,	8.44412229,	8.44645103,	8.44803241,	8.44910856,	8.44984275,	8.45034215,	8.45068265,	8.45091471,	8.45107279,	8.45118045,	8.45125383,	8.45130381,	8.45133786,	8.45136106,	8.45137687,	8.45138764,	8.45139497},
            {6.17602759,	6.24877093,	6.29240917,	6.32000771,	6.33787980,	6.34971097,	6.35774732,	6.36313638,	6.36681846,	6.36933194,	6.37103737,	6.37219727,	6.37298830,	6.37352620,	6.37389289,	6.37414276,	6.37431295,	6.37442887,	6.37450786,	6.37456167,	6.37459833,	6.37462330,	6.37464032,	6.37465191,	6.37465981},
            {4.53884447,	4.61577449,	4.66222352,	4.69165526,	4.71069896,	4.72328331,	4.73181572,	4.73752873,	4.74142764,	4.74408687,	4.74589011,	4.74711601,	4.74795180,	4.74852003,	4.74890734,	4.74917123,	4.74935097,	4.74947338,	4.74955680,	4.74961361,	4.74965232,	4.74967869,	4.74969666,	4.74970890,	4.74971724},
            {3.27609786,	3.35637996,	3.40504608,	3.43590902,	3.45586058,	3.46902535,	3.47793848,	3.48389942,	3.48796392,	3.49073430,	3.49261205,	3.49388820,	3.49475805,	3.49534935,	3.49575234,	3.49602690,	3.49621390,	3.49634124,	3.49642802,	3.49648712,	3.49652739,	3.49655483,	3.49657352,	3.49658625,	3.49659493},
            {2.31770872,	2.40060114,	2.45096699,	2.48291456,	2.50354805,	2.51714587,	2.52634164,	2.53248593,	2.53667258,	2.53952478,	2.54145732,	2.54277037,	2.54366523,	2.54427346,	2.54468795,	2.54497034,	2.54516265,	2.54529361,	2.54538286,	2.54544364,	2.54548505,	2.54551326,	2.54553249,	2.54554558,	2.54555450},
            {1.60101852,	1.68589154,	1.73752652,	1.77027381,	1.79140505,	1.80531646,	1.81471565,	1.82099130,	1.82526517,	1.82817567,	1.83014716,	1.83148643,	1.83239904,	1.83301928,	1.83344192,	1.83372985,	1.83392594,	1.83405947,	1.83415046,	1.83421243,	1.83425465,	1.83428341,	1.83430301,	1.83431636,	1.83432546},
            {1.07265581,	1.15899605,	1.21155606,	1.24487847,	1.26636368,	1.28049607,	1.29003760,	1.29640467,	1.30073900,	1.30368979,	1.30568815,	1.30704549,	1.30797031,	1.30859880,	1.30902705,	1.30931879,	1.30951747,	1.30965276,	1.30974495,	1.30980774,	1.30985052,	1.30987966,	1.30989951,	1.30991304,	1.30992226},
            {0.68798090,	0.77538676,	0.82860788,	0.86233563,	0.88406731,	0.89835205,	0.90799091,	0.91442012,	0.91879535,	0.92177330,	0.92378975,	0.92515921,	0.92609222,	0.92672625,	0.92715826,	0.92745255,	0.92765295,	0.92778943,	0.92788242,	0.92794575,	0.92798890,	0.92801830,	0.92803833,	0.92805197,	0.92806127},
            {0.41083196,	0.49899956,	0.55268582,	0.58669468,	0.60859512,	0.62298302,	0.63268720,	0.63915781,	0.64356014,	0.64655604,	0.64858438,	0.64996181,	0.65090020,	0.65153785,	0.65197232,	0.65226828,	0.65246982,	0.65260707,	0.65270059,	0.65276428,	0.65280767,	0.65283723,	0.65285737,	0.65287110,	0.65288044},
            {0.21288424,	0.30158861,	0.35559742,	0.38979831,	0.41181240,	0.42626893,	0.43601611,	0.44251376,	0.44693368,	0.44994116,	0.45197716,	0.45335971,	0.45430154,	0.45494151,	0.45537756,	0.45567459,	0.45587685,	0.45601459,	0.45610844,	0.45617236,	0.45621591,	0.45624558,	0.45626579,	0.45627956,	0.45628895},
            {0.07270260,	0.16177990,	0.21600921,	0.25033927,	0.27242865,	0.28693000,	0.29670494,	0.30321986,	0.30765094,	0.31066572,	0.31270654,	0.31409228,	0.31503627,	0.31567769,	0.31611472,	0.31641241,	0.31661513,	0.31675317,	0.31684724,	0.31691130,	0.31695494,	0.31698468,	0.31700494,	0.31701874,	0.31702814},
            {-0.02573835,	0.06359506,	0.11797342,	0.15238941,	0.17452807,	0.18905833,	0.19885093,	0.20537672,	0.20981475,	0.21283406,	0.21487783,	0.21626555,	0.21721085,	0.21785316,	0.21829078,	0.21858888,	0.21879188,	0.21893011,	0.21902430,	0.21908844,	0.21913215,	0.21916193,	0.21918221,	0.21919603,	0.21920544},
            {-0.09435380,	-0.00484566,	0.04963298,	0.08410592,	0.10627675,	0.12082559,	0.13062939,	0.13716200,	0.14160435,	0.14462645,	0.14667204,	0.14806096,	0.14900706,	0.14964991,	0.15008790,	0.15038624,	0.15058940,	0.15072775,	0.15082201,	0.15088621,	0.15092996,	0.15095976,	0.15098006,	0.15099389,	0.15100331},
            {-0.14190770,	-0.05228049,	0.00226574,	0.03677660,	0.05896856,	0.07352946,	0.08334043,	0.08987736,	0.09432243,	0.09734626,	0.09939299,	0.10078265,	0.10172925,	0.10237243,	0.10281064,	0.10310913,	0.10331240,	0.10345081,	0.10354512,	0.10360935,	0.10365312,	0.10368293,	0.10370324,	0.10371708,	0.10372651}
            };
        private static double[,] bc1TableH34A = {
            {12.83499683,	12.83271595,	12.83592532,	12.84049064,	12.84464386,	12.84791292,	12.85035744,	12.85209158,	12.85331753,	12.85417257,	12.85476080,	12.85516448,	12.85544142,	12.85563050,	12.85575973,	12.85584796,	12.85590812,	12.85594913,	12.85597710,	12.85599615,	12.85600914,	12.85601798,	12.85602401,	12.85602812,	12.85603092},
            {10.22157648,	10.21796670,	10.21926718,	10.22210589,	10.22492648,	10.22723056,	10.22898761,	10.23024844,	10.23114613,	10.23177508,	10.23220906,	10.23250748,	10.23271248,	10.23285256,	10.23294836,	10.23301379,	10.23305842,	10.23308885,	10.23310960,	10.23312374,	10.23313338,	10.23313995,	10.23314442,	10.23314747,	10.23314955},
            {8.03693018,	8.03287042,	8.03301360,	8.03468365,	8.03655762,	8.03815787,	8.03940535,	8.04031174,	8.04096194,	8.04141967,	8.04173649,	8.04195479,	8.04210495,	8.04220765,	8.04227794,	8.04232596,	8.04235872,	8.04238107,	8.04239630,	8.04240669,	8.04241377,	8.04241859,	8.04242188,	8.04242412,	8.04242564},
            {6.26989780,	6.26585341,	6.26531436,	6.26619936,	6.26740602,	6.26849783,	6.26937193,	6.27001629,	6.27048249,	6.27081245,	6.27104161,	6.27119987,	6.27130889,	6.27138353,	6.27143464,	6.27146958,	6.27149343,	6.27150969,	6.27152079,	6.27152835,	6.27153350,	6.27153701,	6.27153941,	6.27154104,	6.27154215},
            {4.84320482,	4.83939681,	4.83845387,	4.83879665,	4.83952033,	4.84023596,	4.84083038,	4.84127702,	4.84160372,	4.84183651,	4.84199888,	4.84211132,	4.84218892,	4.84224211,	4.84227857,	4.84230350,	4.84232053,	4.84233214,	4.84234007,	4.84234547,	4.84234915,	4.84235166,	4.84235337,	4.84235453,	4.84235533},
            {3.69709852,	3.69361913,	3.69243716,	3.69239508,	3.69276044,	3.69319154,	3.69357222,	3.69386681,	3.69408583,	3.69424342,	3.69435402,	3.69443091,	3.69448411,	3.69452064,	3.69454571,	3.69456287,	3.69457459,	3.69458259,	3.69458805,	3.69459177,	3.69459430,	3.69459603,	3.69459721,	3.69459801,	3.69459856},
            {2.78217752,	2.77904861,	2.77772313,	2.77739837,	2.77749016,	2.77770057,	2.77791409,	2.77808919,	2.77822332,	2.77832153,	2.77839119,	2.77843995,	2.77847383,	2.77849717,	2.77851321,	2.77852420,	2.77853172,	2.77853685,	2.77854036,	2.77854274,	2.77854437,	2.77854549,	2.77854624,	2.77854676,	2.77854711},
            {2.06272207,	2.05992120,	2.05850278,	2.05796102,	2.05783726,	2.05787198,	2.05795173,	2.05803091,	2.05809678,	2.05814717,	2.05818384,	2.05820991,	2.05822821,	2.05824090,	2.05824966,	2.05825568,	2.05825980,	2.05826262,	2.05826455,	2.05826587,	2.05826676,	2.05826737,	2.05826779,	2.05826808,	2.05826827},
            {1.50216519,	1.49964363,	1.49815103,	1.49743021,	1.49712773,	1.49701650,	1.49698498,	1.49698433,	1.49699336,	1.49700392,	1.49701310,	1.49702027,	1.49702559,	1.49702940,	1.49703209,	1.49703396,	1.49703526,	1.49703615,	1.49703676,	1.49703718,	1.49703747,	1.49703767,	1.49703780,	1.49703789,	1.49703795},
            {1.07416984,	1.07186085,	1.07029228,	1.06941264,	1.06895482,	1.06871767,	1.06859050,	1.06852134,	1.06848166,	1.06845810,	1.06844375,	1.06843475,	1.06842895,	1.06842517,	1.06842267,	1.06842100,	1.06841988,	1.06841912,	1.06841861,	1.06841826,	1.06841803,	1.06841787,	1.06841776,	1.06841768,	1.06841763},
            {0.75373470,	0.75156376,	0.74990528,	0.74887558,	0.74827669,	0.74792692,	0.74771485,	0.74758517,	0.74750254,	0.74744897,	0.74741394,	0.74739072,	0.74737517,	0.74736472,	0.74735767,	0.74735288,	0.74734964,	0.74734744,	0.74734594,	0.74734492,	0.74734422,	0.74734375,	0.74734343,	0.74734321,	0.74734306},
            {0.51901094,	0.51690448,	0.51513777,	0.51396131,	0.51323082,	0.51277805,	0.51248913,	0.51230495,	0.51218381,	0.51210337,	0.51204985,	0.51201394,	0.51198968,	0.51197329,	0.51196217,	0.51195462,	0.51194948,	0.51194599,	0.51194361,	0.51194199,	0.51194089,	0.51194014,	0.51193963,	0.51193928,	0.51193904},
            {0.35114421,	0.34903750,	0.34714633,	0.34582587,	0.34497201,	0.34442460,	0.34406582,	0.34383242,	0.34367662,	0.34357207,	0.34350198,	0.34345471,	0.34342267,	0.34340097,	0.34338621,	0.34337618,	0.34336935,	0.34336471,	0.34336154,	0.34335939,	0.34335792,	0.34335692,	0.34335624,	0.34335578,	0.34335546},
            {0.23418885,	0.23203181,	0.23000674,	0.22854794,	0.22758008,	0.22694683,	0.22652531,	0.22624798,	0.22606136,	0.22593541,	0.22585064,	0.22579333,	0.22575440,	0.22572799,	0.22571003,	0.22569781,	0.22568949,	0.22568382,	0.22567997,	0.22567734,	0.22567555,	0.22567433,	0.22567350,	0.22567294,	0.22567255},
            {0.15468136,	0.15244125,	0.15028125,	0.14869380,	0.14762322,	0.14691379,	0.14643710,	0.14612135,	0.14590785,	0.14576329,	0.14566579,	0.14559975,	0.14555484,	0.14552437,	0.14550363,	0.14548951,	0.14547989,	0.14547335,	0.14546889,	0.14546586,	0.14546379,	0.14546238,	0.14546142,	0.14546077,	0.14546032},
            {0.10198235,	0.09964303,	0.09735524,	0.09565274,	0.09449251,	0.09371749,	0.09319363,	0.09284517,	0.09260888,	0.09244856,	0.09234027,	0.09226686,	0.09221691,	0.09218300,	0.09215991,	0.09214419,	0.09213349,	0.09212620,	0.09212123,	0.09211785,	0.09211555,	0.09211398,	0.09211291,	0.09211218,	0.09211169},
            {0.06785784,	0.06541673,	0.06301426,	0.06121274,	0.05997685,	0.05914703,	0.05858401,	0.05820852,	0.05795342,	0.05778012,	0.05766296,	0.05758350,	0.05752940,	0.05749267,	0.05746765,	0.05745061,	0.05743901,	0.05743111,	0.05742573,	0.05742207,	0.05741957,	0.05741787,	0.05741671,	0.05741592,	0.05741539},
            {0.04623840,	0.04370234,	0.04120174,	0.03931808,	0.03802038,	0.03714616,	0.03655159,	0.03615437,	0.03588420,	0.03570051,	0.03557626,	0.03549195,	0.03543454,	0.03539555,	0.03536899,	0.03535090,	0.03533859,	0.03533020,	0.03532449,	0.03532060,	0.03531795,	0.03531614,	0.03531491,	0.03531407,	0.03531350},
            {0.03278887,	0.03017003,	0.02758875,	0.02563914,	0.02429239,	0.02338319,	0.02276386,	0.02234964,	0.02206769,	0.02187589,	0.02174610,	0.02165802,	0.02159803,	0.02155728,	0.02152953,	0.02151062,	0.02149775,	0.02148898,	0.02148301,	0.02147894,	0.02147617,	0.02147429,	0.02147300,	0.02147212,	0.02147153},
            {0.02455447,	0.02186684,	0.01922133,	0.01722016,	0.01583542,	0.01489929,	0.01426095,	0.01383371,	0.01354275,	0.01334476,	0.01321075,	0.01311978,	0.01305783,	0.01301574,	0.01298707,	0.01296754,	0.01295424,	0.01294519,	0.01293902,	0.01293482,	0.01293195,	0.01293000,	0.01292868,	0.01292777,	0.01292715},
            {0.01960824,	0.01686545,	0.01417008,	0.01212945,	0.01071589,	0.00975941,	0.00910676,	0.00866973,	0.00837201,	0.00816937,	0.00803220,	0.00793907,	0.00787564,	0.00783255,	0.00780319,	0.00778320,	0.00776958,	0.00776031,	0.00775399,	0.00774969,	0.00774676,	0.00774476,	0.00774340,	0.00774247,	0.00774184},
            {0.01670806,	0.01392234,	0.01118915,	0.00911896,	0.00768395,	0.00671238,	0.00604915,	0.00560489,	0.00530218,	0.00509611,	0.00495661,	0.00486189,	0.00479738,	0.00475355,	0.00472368,	0.00470334,	0.00468950,	0.00468006,	0.00467364,	0.00466926,	0.00466628,	0.00466425,	0.00466287,	0.00466192,	0.00466128},
            {0.01504404,	0.01222586,	0.00946464,	0.00737274,	0.00592205,	0.00493950,	0.00426858,	0.00381908,	0.00351276,	0.00330421,	0.00316302,	0.00306715,	0.00300185,	0.00295748,	0.00292726,	0.00290667,	0.00289265,	0.00288310,	0.00287660,	0.00287217,	0.00286915,	0.00286709,	0.00286569,	0.00286474,	0.00286409},
            {0.01409742,	0.01125534,	0.00847374,	0.00636619,	0.00490425,	0.00391384,	0.00323742,	0.00278418,	0.00247528,	0.00226496,	0.00212256,	0.00202587,	0.00196001,	0.00191526,	0.00188478,	0.00186401,	0.00184987,	0.00184024,	0.00183368,	0.00182922,	0.00182617,	0.00182410,	0.00182268,	0.00182172,	0.00182107},
            {0.01355228,	0.01069294,	0.00789680,	0.00577813,	0.00430822,	0.00331225,	0.00263195,	0.00217606,	0.00186534,	0.00165377,	0.00151053,	0.00141326,	0.00134701,	0.00130199,	0.00127132,	0.00125043,	0.00123621,	0.00122652,	0.00121992,	0.00121542,	0.00121236,	0.00121028,	0.00120885,	0.00120789,	0.00120723}
            };
        private static double[,] bc1TableL12P = {
            {50.09039381,	50.08141885,	50.07544041,	50.07139618,	50.06868622,	50.06686635,	50.0656243,	50.06479081,	50.06422175,	50.06383372,	50.06357071,	50.06339197,	50.06327015,	50.06318735,	50.06313092,	50.06309248,	50.0630663,	50.06304847,	50.06303632,	50.06302805,	50.06302241,	50.06301857,	50.06301595,	50.06301417,	50.06301296},
            {41.0434659,	41.03572079,	41.03053335,	41.02701014,	41.02464251,	41.0230493,	41.02196041,	41.02122898,	41.02072926,	41.02038836,	41.02015721,	41.0200001,	41.019893,	41.0198202,	41.01977058,	41.01973678,	41.01971376,	41.01969808,	41.01968739,	41.01968012,	41.01967516,	41.01967178,	41.01966948,	41.01966791,	41.01966684},
            {33.36850909,	33.36185001,	33.35736757,	33.35431202,	33.35225325,	33.35086533,	33.34991551,	33.34927693,	33.34884038,	33.34854244,	33.34834037,	33.34820299,	33.34810933,	33.34804566,	33.34800226,	33.34797269,	33.34795256,	33.34793884,	33.3479295,	33.34792313,	33.34791879,	33.34791584,	33.34791383,	33.34791246,	33.34791152},
            {27.04025736,	27.03453929,	27.03067246,	27.02802766,	27.02624135,	27.02503506,	27.02420857,	27.02365246,	27.02327207,	27.02301236,	27.02283617,	27.02271637,	27.02263468,	27.02257915,	27.02254129,	27.0225155,	27.02249793,	27.02248597,	27.02247781,	27.02247226,	27.02246848,	27.0224659,	27.02246414,	27.02246295,	27.02246213},
            {21.80503275,	21.80014825,	21.79683036,	21.79455368,	21.79301247,	21.79197002,	21.791255,	21.79077351,	21.790444,	21.79021894,	21.79006622,	21.78996236,	21.78989153,	21.78984338,	21.78981055,	21.78978818,	21.78977295,	21.78976257,	21.7897555,	21.78975069,	21.7897474,	21.78974517,	21.78974365,	21.78974261,	21.7897419},
            {17.47029759,	17.46616731,	17.46334877,	17.46140836,	17.46009171,	17.45919973,	17.45858722,	17.45817445,	17.45789181,	17.4576987,	17.45756763,	17.45747848,	17.45741767,	17.45737633,	17.45734814,	17.45732894,	17.45731585,	17.45730695,	17.45730087,	17.45729674,	17.45729392,	17.457292,	17.45729069,	17.4572898,	17.4572892},
            {13.88000563,	13.87656917,	13.87421171,	13.87258272,	13.87147452,	13.87072243,	13.87020535,	13.86985659,	13.86961766,	13.86945434,	13.86934346,	13.86926803,	13.86921657,	13.86918158,	13.86915773,	13.86914147,	13.8691304,	13.86912286,	13.86911772,	13.86911422,	13.86911184,	13.86911021,	13.86910911,	13.86910835,	13.86910784},
            {10.92999874,	10.92720077,	10.92526846,	10.9239271,	10.9230117,	10.92238911,	10.92196045,	10.92167103,	10.92147261,	10.92133693,	10.92124478,	10.92118208,	10.9211393,	10.92111021,	10.92109037,	10.92107685,	10.92106765,	10.92106138,	10.9210571,	10.92105419,	10.92105221,	10.92105086,	10.92104994,	10.92104931,	10.92104888},
            {8.510283907,	8.508071629,	8.506529407,	8.505452076,	8.504713725,	8.504210107,	8.503862675,	8.503627796,	8.503466623,	8.50335634,	8.50328141,	8.503230408,	8.503195609,	8.503171938,	8.503155798,	8.503144799,	8.503137306,	8.503132203,	8.503128725,	8.503126356,	8.503124742,	8.503123642,	8.503122893,	8.503122383,	8.503122035},
            {6.549801088,	6.548113965,	6.546921048,	6.546079967,	6.545499967,	6.545102729,	6.544827927,	6.544641801,	6.54451392,	6.544426342,	6.544366804,	6.544326262,	6.544298593,	6.544279768,	6.544266931,	6.544258182,	6.544252222,	6.544248162,	6.544245395,	6.544243511,	6.544242226,	6.544241352,	6.544240756,	6.54424035,	6.544240073},
            {4.979383496,	4.978153912,	4.977264518,	4.97662837,	4.976185571,	4.975880435,	4.975668482,	4.975524529,	4.97542544,	4.975357495,	4.975311264,	4.975279766,	4.97525826,	4.975243625,	4.975233643,	4.975226839,	4.975222204,	4.975219046,	4.975216894,	4.975215428,	4.975214429,	4.975213749,	4.975213285,	4.975212969,	4.975212754},
            {3.737950617,	3.737106199,	3.736471359,	3.736006639,	3.735678408,	3.735450088,	3.735290509,	3.735181679,	3.735106562,	3.735054957,	3.735019801,	3.734995827,	3.734979449,	3.7349683,	3.734960693,	3.734955507,	3.734951973,	3.734949566,	3.734947925,	3.734946808,	3.734946046,	3.734945527,	3.734945174,	3.734944933,	3.734944769},
            {2.771072823,	2.770540713,	2.770111303,	2.769784472,	2.76954818,	2.769381404,	2.76926374,	2.769183,	2.769127041,	2.769088493,	2.769062183,	2.769044219,	2.769031936,	2.76902357,	2.769017859,	2.769013965,	2.769011311,	2.769009503,	2.769008271,	2.769007431,	2.769006859,	2.769006469,	2.769006204,	2.769006023,	2.7690059},
            {2.030522953,	2.030234428,	2.029964358,	2.029744053,	2.029578588,	2.02945913,	2.029373649,	2.029314453,	2.029273182,	2.029244637,	2.029225103,	2.029211741,	2.029202594,	2.029196358,	2.0291921,	2.029189195,	2.029187215,	2.029185865,	2.029184945,	2.029184318,	2.029183891,	2.0291836,	2.029183402,	2.029183267,	2.029183175},
            {1.471697119,	1.471592275,	1.471441604,	1.47130076,	1.471187952,	1.471103592,	1.471041943,	1.470998686,	1.47096827,	1.470947115,	1.470932584,	1.47092262,	1.470915788,	1.470911125,	1.470907938,	1.470905763,	1.47090428,	1.470903269,	1.47090258,	1.47090211,	1.47090179,	1.470901572,	1.470901423,	1.470901322,	1.470901253},
            {1.056131337,	1.056160806,	1.056096833,	1.056013385,	1.055938469,	1.055879298,	1.055834721,	1.055802864,	1.055780207,	1.055764331,	1.055753373,	1.055745834,	1.055740654,	1.055737113,	1.05573469,	1.055733036,	1.055731907,	1.055731137,	1.055730613,	1.055730255,	1.055730011,	1.055729845,	1.055729732,	1.055729655,	1.055729602},
            {0.750785318,	0.750910127,	0.750907197,	0.750863915,	0.750815398,	0.750773718,	0.750740969,	0.750716999,	0.750699702,	0.750687471,	0.750678978,	0.750673112,	0.750669071,	0.750666304,	0.750664409,	0.750663113,	0.750662229,	0.750661626,	0.750661214,	0.750660934,	0.750660742,	0.750660612,	0.750660523,	0.750660463,	0.750660422},
            {0.529153418,	0.529343803,	0.529382463,	0.529366348,	0.529335589,	0.52930563,	0.529280783,	0.529262073,	0.529248346,	0.52923854,	0.529231686,	0.529226932,	0.529223647,	0.529221394,	0.529219849,	0.529218792,	0.52921807,	0.529217577,	0.529217241,	0.529217012,	0.529216856,	0.529216749,	0.529216677,	0.529216627,	0.529216594},
            {0.370305604,	0.370539897,	0.370606107,	0.37060784,	0.370588672,	0.370566328,	0.370546599,	0.370531286,	0.370519863,	0.370511619,	0.37050582,	0.370501781,	0.370498984,	0.370497061,	0.370495741,	0.370494837,	0.370494219,	0.370493798,	0.37049351,	0.370493314,	0.37049318,	0.370493089,	0.370493027,	0.370492984,	0.370492955},
            {0.257813079,	0.258076323,	0.258160497,	0.258173763,	0.258162036,	0.258144555,	0.258128083,	0.258114927,	0.258104962,	0.258097707,	0.258092575,	0.258088988,	0.258086498,	0.258084784,	0.258083606,	0.258082798,	0.258082247,	0.25808187,	0.258081613,	0.258081437,	0.258081318,	0.258081236,	0.25808118,	0.258081143,	0.258081117},
            {0.178897889,	0.179180195,	0.179276075,	0.179296794,	0.179289842,	0.179275469,	0.179261069,	0.179249282,	0.179240241,	0.179233611,	0.179228901,	0.1792256,	0.179223304,	0.179221721,	0.179220633,	0.179219887,	0.179219377,	0.179219028,	0.17921879,	0.179218628,	0.179218517,	0.179218442,	0.17921839,	0.179218355,	0.179218331},
            {0.123898873,	0.124193858,	0.124297459,	0.124323058,	0.124319217,	0.124306857,	0.124293797,	0.124282893,	0.124274448,	0.12426822,	0.124263781,	0.124260663,	0.124258492,	0.124256994,	0.124255963,	0.124255256,	0.124254772,	0.124254442,	0.124254216,	0.124254063,	0.124253958,	0.124253886,	0.124253837,	0.124253804,	0.124253782},
            {0.085715399,	0.086018965,	0.08612776,	0.086156627,	0.08615486,	0.086143841,	0.08613167,	0.08612135,	0.086113299,	0.086107337,	0.086103077,	0.086100081,	0.086097992,	0.08609655,	0.086095557,	0.086094876,	0.08609441,	0.086094092,	0.086093874,	0.086093726,	0.086093625,	0.086093556,	0.086093509,	0.086093477,	0.086093455},
            {0.059256264,	0.059565758,	0.059678133,	0.059709247,	0.059708904,	0.059698802,	0.05968724,	0.059677321,	0.059669539,	0.059663759,	0.059659622,	0.059656708,	0.059654675,	0.059653271,	0.059652305,	0.059651641,	0.059651187,	0.059650877,	0.059650665,	0.059650521,	0.059650422,	0.059650355,	0.059650309,	0.059650278,	0.059650257},
            {0.04093065,	0.041244328,	0.04135923,	0.041391932,	0.041392594,	0.041383142,	0.04137201,	0.041362374,	0.041354782,	0.041349131,	0.04134508,	0.041342225,	0.041340232,	0.041338855,	0.041337906,	0.041337256,	0.04133681,	0.041336506,	0.041336298,	0.041336156,	0.041336059,	0.041335993,	0.041335948,	0.041335918,	0.041335897}
            };
        private static double[,] bc1TableL12A = {
            {6.09059909,	6.09075087,	6.09090848,	6.09104177,	6.09114354,	6.09121764,	6.09127092,	6.09130792,	6.09133377,	6.09135166,	6.09136392,	6.09137230,	6.09137804,	6.09138196,	6.09138464,	6.09138646,	6.09138770,	6.09138855,	6.09138913,	6.09138952,	6.09138979,	6.09138997,	6.09139010,	6.09139018,	6.09139024},
            {4.80034251,	4.80038877,	4.80046459,	4.80053712,	4.80059564,	4.80063952,	4.80067163,	4.80069416,	4.80071001,	4.80072103,	4.80072860,	4.80073379,	4.80073735,	4.80073978,	4.80074144,	4.80074258,	4.80074335,	4.80074388,	4.80074424,	4.80074448,	4.80074465,	4.80074476,	4.80074484,	4.80074489,	4.80074493},
            {3.72697436,	3.72694699,	3.72696395,	3.72699202,	3.72701858,	3.72704000,	3.72705629,	3.72706800,	3.72707636,	3.72708222,	3.72708628,	3.72708907,	3.72709099,	3.72709230,	3.72709320,	3.72709381,	3.72709423,	3.72709451,	3.72709471,	3.72709484,	3.72709493,	3.72709499,	3.72709504,	3.72709506,	3.72709508},
            {2.86464585,	2.86456946,	2.86454561,	2.86454223,	2.86454592,	2.86455113,	2.86455598,	2.86455982,	2.86456273,	2.86456483,	2.86456632,	2.86456736,	2.86456808,	2.86456858,	2.86456892,	2.86456915,	2.86456931,	2.86456942,	2.86456950,	2.86456955,	2.86456958,	2.86456961,	2.86456962,	2.86456963,	2.86456964},
            {2.17473622,	2.17462772,	2.17457564,	2.17454993,	2.17453713,	2.17453058,	2.17452706,	2.17452514,	2.17452404,	2.17452338,	2.17452298,	2.17452273,	2.17452257,	2.17452246,	2.17452239,	2.17452235,	2.17452232,	2.17452229,	2.17452228,	2.17452227,	2.17452226,	2.17452226,	2.17452226,	2.17452225,	2.17452225},
            {1.62717689,	1.62704699,	1.62697480,	1.62693272,	1.62690767,	1.62689229,	1.62688248,	1.62687620,	1.62687206,	1.62686930,	1.62686746,	1.62686623,	1.62686539,	1.62686483,	1.62686445,	1.62686419,	1.62686401,	1.62686389,	1.62686381,	1.62686375,	1.62686371,	1.62686369,	1.62686367,	1.62686366,	1.62686365},
            {1.19686293,	1.19671724,	1.19662946,	1.19657444,	1.19653959,	1.19651711,	1.19650220,	1.19649240,	1.19648580,	1.19648134,	1.19647833,	1.19647630,	1.19647492,	1.19647399,	1.19647335,	1.19647292,	1.19647262,	1.19647242,	1.19647228,	1.19647219,	1.19647213,	1.19647208,	1.19647205,	1.19647203,	1.19647202},
            {0.86507083,	0.86491099,	0.86480934,	0.86474285,	0.86469932,	0.86467057,	0.86465116,	0.86463823,	0.86462945,	0.86462349,	0.86461945,	0.86461672,	0.86461485,	0.86461359,	0.86461273,	0.86461214,	0.86461174,	0.86461147,	0.86461128,	0.86461115,	0.86461107,	0.86461101,	0.86461097,	0.86461094,	0.86461092},
            {0.61262391,	0.61244861,	0.61233276,	0.61225478,	0.61220270,	0.61216778,	0.61214398,	0.61212802,	0.61211712,	0.61210970,	0.61210466,	0.61210124,	0.61209891,	0.61209733,	0.61209625,	0.61209551,	0.61209501,	0.61209467,	0.61209444,	0.61209428,	0.61209417,	0.61209410,	0.61209405,	0.61209401,	0.61209399},
            {0.42511965,	0.42492608,	0.42479463,	0.42470446,	0.42464344,	0.42460216,	0.42457384,	0.42455477,	0.42454172,	0.42453280,	0.42452675,	0.42452264,	0.42451983,	0.42451792,	0.42451662,	0.42451574,	0.42451513,	0.42451472,	0.42451444,	0.42451425,	0.42451412,	0.42451403,	0.42451397,	0.42451393,	0.42451390},
            {0.28899098,	0.28877612,	0.28862751,	0.28852432,	0.28845389,	0.28840598,	0.28837300,	0.28835072,	0.28833545,	0.28832500,	0.28831791,	0.28831308,	0.28830979,	0.28830755,	0.28830602,	0.28830498,	0.28830427,	0.28830379,	0.28830346,	0.28830324,	0.28830309,	0.28830298,	0.28830291,	0.28830286,	0.28830283},
            {0.19251326,	0.19227490,	0.19210812,	0.19199143,	0.19191137,	0.19185673,	0.19181902,	0.19179352,	0.19177602,	0.19176404,	0.19175590,	0.19175036,	0.19174658,	0.19174401,	0.19174225,	0.19174106,	0.19174024,	0.19173969,	0.19173931,	0.19173905,	0.19173888,	0.19173876,	0.19173868,	0.19173862,	0.19173858},
            {0.12583198,	0.12556930,	0.12538426,	0.12525421,	0.12516473,	0.12510353,	0.12506124,	0.12503261,	0.12501295,	0.12499949,	0.12499035,	0.12498412,	0.12497987,	0.12497697,	0.12497500,	0.12497366,	0.12497274,	0.12497212,	0.12497169,	0.12497140,	0.12497121,	0.12497107,	0.12497098,	0.12497092,	0.12497088},
            {0.08093040,	0.08064418,	0.08044179,	0.08029920,	0.08020093,	0.08013366,	0.08008713,	0.08005562,	0.08003397,	0.08001915,	0.08000907,	0.08000221,	0.07999752,	0.07999434,	0.07999216,	0.07999068,	0.07998967,	0.07998899,	0.07998852,	0.07998820,	0.07998798,	0.07998783,	0.07998773,	0.07998766,	0.07998762},
            {0.05136003,	0.05105229,	0.05083428,	0.05068048,	0.05057440,	0.05050174,	0.05045146,	0.05041741,	0.05039401,	0.05037798,	0.05036709,	0.05035967,	0.05035461,	0.05035116,	0.05034881,	0.05034721,	0.05034612,	0.05034538,	0.05034487,	0.05034453,	0.05034429,	0.05034413,	0.05034402,	0.05034395,	0.05034390},
            {0.03228859,	0.03196209,	0.03173062,	0.03156723,	0.03145449,	0.03137725,	0.03132379,	0.03128758,	0.03126270,	0.03124565,	0.03123406,	0.03122617,	0.03122079,	0.03121712,	0.03121463,	0.03121292,	0.03121176,	0.03121097,	0.03121043,	0.03121007,	0.03120982,	0.03120965,	0.03120953,	0.03120945,	0.03120940},
            {0.02025549,	0.01991328,	0.01967062,	0.01949931,	0.01938108,	0.01930007,	0.01924401,	0.01920603,	0.01917993,	0.01916205,	0.01914990,	0.01914162,	0.01913597,	0.01913213,	0.01912951,	0.01912772,	0.01912650,	0.01912567,	0.01912511,	0.01912472,	0.01912446,	0.01912428,	0.01912416,	0.01912408,	0.01912402},
            {0.01287109,	0.01251621,	0.01226458,	0.01208693,	0.01196434,	0.01188034,	0.01182221,	0.01178282,	0.01175576,	0.01173722,	0.01172462,	0.01171603,	0.01171018,	0.01170619,	0.01170347,	0.01170162,	0.01170036,	0.01169950,	0.01169891,	0.01169851,	0.01169824,	0.01169806,	0.01169793,	0.01169785,	0.01169779},
            {0.00846115,	0.00809640,	0.00783782,	0.00765529,	0.00752934,	0.00744303,	0.00738331,	0.00734285,	0.00731504,	0.00729600,	0.00728305,	0.00727424,	0.00726822,	0.00726412,	0.00726133,	0.00725943,	0.00725813,	0.00725725,	0.00725665,	0.00725624,	0.00725596,	0.00725577,	0.00725564,	0.00725555,	0.00725549},
            {0.00587030,	0.00549811,	0.00523432,	0.00504814,	0.00491968,	0.00483166,	0.00477075,	0.00472949,	0.00470113,	0.00468171,	0.00466851,	0.00465952,	0.00465338,	0.00464920,	0.00464636,	0.00464442,	0.00464309,	0.00464219,	0.00464158,	0.00464116,	0.00464088,	0.00464068,	0.00464055,	0.00464046,	0.00464040},
            {0.00434491,	0.00396727,	0.00369966,	0.00351081,	0.00338052,	0.00329125,	0.00322947,	0.00318762,	0.00315887,	0.00313917,	0.00312578,	0.00311666,	0.00311044,	0.00310621,	0.00310332,	0.00310135,	0.00310001,	0.00309910,	0.00309848,	0.00309805,	0.00309776,	0.00309757,	0.00309743,	0.00309734,	0.00309728},
            {0.00342662,	0.00304503,	0.00277468,	0.00258392,	0.00245230,	0.00236213,	0.00229974,	0.00225747,	0.00222843,	0.00220854,	0.00219501,	0.00218581,	0.00217952,	0.00217524,	0.00217233,	0.00217034,	0.00216899,	0.00216806,	0.00216743,	0.00216701,	0.00216671,	0.00216652,	0.00216638,	0.00216629,	0.00216623},
            {0.00285148,	0.00246709,	0.00219478,	0.00200265,	0.00187010,	0.00177930,	0.00171646,	0.00167390,	0.00164465,	0.00162462,	0.00161100,	0.00160173,	0.00159540,	0.00159109,	0.00158815,	0.00158615,	0.00158479,	0.00158386,	0.00158323,	0.00158279,	0.00158250,	0.00158230,	0.00158216,	0.00158207,	0.00158201},
            {0.00247262,	0.00208624,	0.00181256,	0.00161946,	0.00148625,	0.00139499,	0.00133185,	0.00128907,	0.00125968,	0.00123955,	0.00122586,	0.00121654,	0.00121018,	0.00120585,	0.00120290,	0.00120089,	0.00119952,	0.00119859,	0.00119795,	0.00119752,	0.00119722,	0.00119702,	0.00119689,	0.00119679,	0.00119673},
            {0.00220938,	0.00182160,	0.00154694,	0.00135316,	0.00121948,	0.00112790,	0.00106454,	0.00102162,	0.00099212,	0.00097192,	0.00095819,	0.00094884,	0.00094245,	0.00093811,	0.00093515,	0.00093313,	0.00093176,	0.00093082,	0.00093018,	0.00092975,	0.00092945,	0.00092925,	0.00092911,	0.00092902,	0.00092895}
            };
        private static double[,] bc1TableL34P = {
            {48.67656631,	48.65855846,	48.64678302,	48.63894962,	48.63377191,	48.63033089,	48.62800037,	48.62644507,	48.62538731,	48.62466801,	48.62418137,	48.62385110,	48.62362620,	48.62347342,	48.62336935,	48.62329847,	48.62325021,	48.62321735,	48.62319496,	48.62317971,	48.62316932,	48.62316224,	48.62315742,	48.62315414,	48.62315190},
            {39.52471824,	39.51035668,	39.50092667,	39.49463949,	39.49047863,	39.48771145,	39.48583654,	39.48458498,	39.48373367,	39.48315471,	39.48276298,	39.48249712,	39.48231607,	39.48219308,	39.48210931,	39.48205225,	39.48201339,	39.48198694,	39.48196891,	39.48195664,	39.48194827,	39.48194257,	39.48193869,	39.48193605,	39.48193425},
            {31.75795328,	31.74685133,	31.73953176,	31.73464288,	31.73140509,	31.72925126,	31.72779187,	31.72681771,	31.72615512,	31.72570452,	31.72539967,	31.72519276,	31.72505187,	31.72495616,	31.72489097,	31.72484657,	31.72481633,	31.72479574,	31.72478172,	31.72477216,	31.72476566,	31.72476122,	31.72475820,	31.72475614,	31.72475474},
            {25.36430198,	25.35602794,	25.35054782,	25.34688213,	25.34445397,	25.34283920,	25.34174551,	25.34101574,	25.34051952,	25.34018215,	25.33995394,	25.33979907,	25.33969362,	25.33962199,	25.33957320,	25.33953997,	25.33951734,	25.33950194,	25.33949144,	25.33948429,	25.33947942,	25.33947611,	25.33947385,	25.33947231,	25.33947126},
            {20.09872582,	20.09291103,	20.08903553,	20.08643950,	20.08472072,	20.08357891,	20.08280640,	20.08229142,	20.08194150,	20.08170372,	20.08154293,	20.08143385,	20.08135960,	20.08130916,	20.08127481,	20.08125142,	20.08123549,	20.08122465,	20.08121726,	20.08121222,	20.08120880,	20.08120646,	20.08120487,	20.08120379,	20.08120305},
            {15.77577758,	15.77209642,	15.76961552,	15.76795058,	15.76685000,	15.76612072,	15.76562854,	15.76530111,	15.76507898,	15.76492821,	15.76482635,	15.76475728,	15.76471029,	15.76467837,	15.76465664,	15.76464185,	15.76463177,	15.76462492,	15.76462024,	15.76461706,	15.76461489,	15.76461342,	15.76461241,	15.76461172,	15.76461126},
            {12.24325169,	12.24140917,	12.24013069,	12.23926896,	12.23870195,	12.23832889,	12.23807883,	12.23791342,	12.23780171,	12.23772613,	12.23767519,	12.23764071,	12.23761727,	12.23760137,	12.23759055,	12.23758318,	12.23757817,	12.23757476,	12.23757243,	12.23757085,	12.23756977,	12.23756903,	12.23756853,	12.23756819,	12.23756796},
            {9.39541522,	9.39512625,	9.39486300,	9.39467922,	9.39456250,	9.39449001,	9.39444426,	9.39441557,	9.39439702,	9.39438489,	9.39437691,	9.39437161,	9.39436805,	9.39436566,	9.39436404,	9.39436295,	9.39436220,	9.39436170,	9.39436135,	9.39436112,	9.39436096,	9.39436085,	9.39436078,	9.39436073,	9.39436069},
            {7.11605204,	7.11705305,	7.11763118,	7.11800855,	7.11826423,	7.11844020,	7.11856326,	7.11864751,	7.11870591,	7.11874617,	7.11877368,	7.11879247,	7.11880533,	7.11881409,	7.11882007,	7.11882415,	7.11882694,	7.11882883,	7.11883012,	7.11883100,	7.11883160,	7.11883201,	7.11883229,	7.11883248,	7.11883261},
            {5.32260469,	5.32464473,	5.32589850,	5.32672552,	5.32727917,	5.32765373,	5.32791163,	5.32808605,	5.32820587,	5.32828794,	5.32834375,	5.32838176,	5.32840771,	5.32842537,	5.32843741,	5.32844562,	5.32845122,	5.32845503,	5.32845762,	5.32845939,	5.32846060,	5.32846142,	5.32846198,	5.32846236,	5.32846262},
            {3.93229932,	3.93515155,	3.93693126,	3.93810729,	3.93889172,	3.93941987,	3.93978195,	3.94002598,	3.94019318,	3.94030750,	3.94038514,	3.94043798,	3.94047402,	3.94049854,	3.94051526,	3.94052665,	3.94053441,	3.94053969,	3.94054330,	3.94054575,	3.94054742,	3.94054856,	3.94054934,	3.94054986,	3.94055022},
            {2.87064962,	2.87411763,	2.87629406,	2.87773235,	2.87868973,	2.87933275,	2.87977264,	2.88006861,	2.88027115,	2.88040951,	2.88050342,	2.88056730,	2.88061087,	2.88064049,	2.88066069,	2.88067445,	2.88068382,	2.88069021,	2.88069456,	2.88069752,	2.88069954,	2.88070092,	2.88070186,	2.88070249,	2.88070293},
            {2.07209177,	2.07601299,	2.07847959,	2.08010882,	2.08119170,	2.08191788,	2.08241400,	2.08274747,	2.08297550,	2.08313119,	2.08323682,	2.08330865,	2.08335763,	2.08339094,	2.08341364,	2.08342911,	2.08343964,	2.08344682,	2.08345171,	2.08345504,	2.08345731,	2.08345886,	2.08345991,	2.08346063,	2.08346112},
            {1.48059269,	1.48483809,	1.48751080,	1.48927491,	1.49044608,	1.49123060,	1.49176609,	1.49212577,	1.49237160,	1.49253938,	1.49265319,	1.49273057,	1.49278333,	1.49281920,	1.49284365,	1.49286031,	1.49287165,	1.49287938,	1.49288465,	1.49288823,	1.49289068,	1.49289234,	1.49289347,	1.49289425,	1.49289477},
            {1.04785707,	1.05232919,	1.05514489,	1.05700201,	1.05823378,	1.05905820,	1.05962055,	1.05999809,	1.06025604,	1.06043204,	1.06055140,	1.06063255,	1.06068787,	1.06072548,	1.06075111,	1.06076858,	1.06078048,	1.06078858,	1.06079410,	1.06079786,	1.06080042,	1.06080217,	1.06080336,	1.06080417,	1.06080472},
            {0.73498821,	0.73961591,	0.74252885,	0.74444878,	0.74572126,	0.74657239,	0.74715267,	0.74754210,	0.74780810,	0.74798956,	0.74811262,	0.74819626,	0.74825329,	0.74829205,	0.74831847,	0.74833648,	0.74834874,	0.74835709,	0.74836278,	0.74836665,	0.74836929,	0.74837109,	0.74837232,	0.74837315,	0.74837372},
            {0.51082350,	0.51555618,	0.51853409,	0.52049566,	0.52179497,	0.52266361,	0.52325561,	0.52365280,	0.52392405,	0.52410907,	0.52423452,	0.52431979,	0.52437792,	0.52441743,	0.52444436,	0.52446271,	0.52447521,	0.52448372,	0.52448952,	0.52449347,	0.52449616,	0.52449799,	0.52449924,	0.52450009,	0.52450067},
            {0.35160558,	0.35640785,	0.35942837,	0.36141698,	0.36273359,	0.36361346,	0.36421295,	0.36461508,	0.36488966,	0.36507694,	0.36520391,	0.36529021,	0.36534904,	0.36538903,	0.36541628,	0.36543485,	0.36544750,	0.36545611,	0.36546198,	0.36546598,	0.36546870,	0.36547056,	0.36547182,	0.36547268,	0.36547327},
            {0.23947380,	0.24432156,	0.24736955,	0.24937543,	0.25070299,	0.25158993,	0.25219410,	0.25259932,	0.25287598,	0.25306465,	0.25319257,	0.25327951,	0.25333877,	0.25337905,	0.25340651,	0.25342521,	0.25343795,	0.25344663,	0.25345254,	0.25345657,	0.25345931,	0.25346118,	0.25346245,	0.25346332,	0.25346391},
            {0.16112830,	0.16600556,	0.16907116,	0.17108798,	0.17242241,	0.17331376,	0.17392084,	0.17432796,	0.17460589,	0.17479543,	0.17492392,	0.17501125,	0.17507078,	0.17511125,	0.17513882,	0.17515761,	0.17517041,	0.17517912,	0.17518506,	0.17518911,	0.17519186,	0.17519374,	0.17519502,	0.17519589,	0.17519648},
            {0.10672812,	0.11162460,	0.11470152,	0.11672530,	0.11806406,	0.11895817,	0.11956706,	0.11997536,	0.12025409,	0.12044416,	0.12057301,	0.12066058,	0.12072027,	0.12076085,	0.12078850,	0.12080734,	0.12082018,	0.12082891,	0.12083487,	0.12083892,	0.12084169,	0.12084357,	0.12084485,	0.12084573,	0.12084632},
            {0.06911773,	0.07402686,	0.07711116,	0.07913944,	0.08048098,	0.08137685,	0.08198689,	0.08239594,	0.08267517,	0.08286557,	0.08299465,	0.08308237,	0.08314217,	0.08318281,	0.08321051,	0.08322938,	0.08324224,	0.08325099,	0.08325695,	0.08326102,	0.08326378,	0.08326567,	0.08326695,	0.08326783,	0.08326843},
            {0.04318089,	0.04809849,	0.05118770,	0.05321895,	0.05456232,	0.05545934,	0.05607013,	0.05647966,	0.05675921,	0.05694984,	0.05707906,	0.05716688,	0.05722674,	0.05726743,	0.05729516,	0.05731406,	0.05732692,	0.05733569,	0.05734166,	0.05734572,	0.05734849,	0.05735038,	0.05735167,	0.05735254,	0.05735314},
            {0.02531643,	0.03023980,	0.03333235,	0.03536561,	0.03671022,	0.03760801,	0.03821930,	0.03862917,	0.03890893,	0.03909970,	0.03922902,	0.03931691,	0.03937681,	0.03941753,	0.03944529,	0.03946419,	0.03947707,	0.03948584,	0.03949181,	0.03949588,	0.03949866,	0.03950055,	0.03950183,	0.03950271,	0.03950331},
            {0.01301588,	0.01794325,	0.02103811,	0.02307277,	0.02441823,	0.02531656,	0.02592821,	0.02633830,	0.02661822,	0.02680908,	0.02693847,	0.02702641,	0.02708634,	0.02712708,	0.02715485,	0.02717377,	0.02718665,	0.02719542,	0.02720140,	0.02720547,	0.02720825,	0.02721014,	0.02721143,	0.02721230,	0.02721290}
            };
        private static double[,] bc1TableL34A = {
            {5.34768108,	5.34905441,	5.35018395,	5.35105163,	5.35168211,	5.35212842,	5.35244387,	5.35266058,	5.35281088,	5.35291447,	5.35298519,	5.35303349,	5.35306652,	5.35308902,	5.35310438,	5.35311485,	5.35312199,	5.35312685,	5.35313017,	5.35313243,	5.35313397,	5.35313501,	5.35313573,	5.35313621,	5.35313655},
            {4.11497529,	4.11601314,	4.11688738,	4.11756719,	4.11806466,	4.11841832,	4.11866897,	4.11884147,	4.11896125,	4.11904387,	4.11910030,	4.11913886,	4.11916523,	4.11918320,	4.11919547,	4.11920383,	4.11920953,	4.11921342,	4.11921607,	4.11921787,	4.11921910,	4.11921994,	4.11922051,	4.11922090,	4.11922116},
            {3.10563787,	3.10641473,	3.10708771,	3.10761831,	3.10800965,	3.10828919,	3.10848790,	3.10862492,	3.10872018,	3.10878595,	3.10883090,	3.10886162,	3.10888264,	3.10889697,	3.10890674,	3.10891341,	3.10891796,	3.10892106,	3.10892317,	3.10892461,	3.10892559,	3.10892626,	3.10892671,	3.10892702,	3.10892723},
            {2.31142710,	2.31200050,	2.31251509,	2.31292765,	2.31323476,	2.31345536,	2.31361271,	2.31372146,	2.31379718,	2.31384950,	2.31388529,	2.31390976,	2.31392651,	2.31393792,	2.31394571,	2.31395103,	2.31395466,	2.31395712,	2.31395881,	2.31395995,	2.31396074,	2.31396127,	2.31396163,	2.31396188,	2.31396205},
            {1.69247029,	1.69287785,	1.69326283,	1.69357860,	1.69381656,	1.69398872,	1.69411207,	1.69419757,	1.69425721,	1.69429848,	1.69432673,	1.69434605,	1.69435928,	1.69436830,	1.69437446,	1.69437866,	1.69438153,	1.69438348,	1.69438481,	1.69438572,	1.69438634,	1.69438676,	1.69438704,	1.69438724,	1.69438737},
            {1.21686344,	1.21712916,	1.21740365,	1.21763703,	1.21781619,	1.21794718,	1.21804165,	1.21810739,	1.21815338,	1.21818525,	1.21820709,	1.21822205,	1.21823229,	1.21823928,	1.21824405,	1.21824731,	1.21824953,	1.21825105,	1.21825208,	1.21825278,	1.21825326,	1.21825358,	1.21825381,	1.21825396,	1.21825406},
            {0.85728486,	0.85742362,	0.85760015,	0.85776085,	0.85788828,	0.85798313,	0.85805227,	0.85810071,	0.85813473,	0.85815838,	0.85817462,	0.85818575,	0.85819338,	0.85819859,	0.85820215,	0.85820458,	0.85820624,	0.85820737,	0.85820814,	0.85820866,	0.85820902,	0.85820926,	0.85820943,	0.85820954,	0.85820962},
            {0.59215366,	0.59217576,	0.59226350,	0.59235882,	0.59243994,	0.59250251,	0.59254906,	0.59258208,	0.59260547,	0.59262180,	0.59263306,	0.59264079,	0.59264610,	0.59264973,	0.59265221,	0.59265390,	0.59265506,	0.59265585,	0.59265638,	0.59265675,	0.59265700,	0.59265717,	0.59265728,	0.59265736,	0.59265742},
            {0.40022974,	0.40014294,	0.40014904,	0.40018476,	0.40022386,	0.40025724,	0.40028341,	0.40030254,	0.40031634,	0.40032610,	0.40033287,	0.40033755,	0.40034077,	0.40034298,	0.40034449,	0.40034552,	0.40034622,	0.40034671,	0.40034703,	0.40034726,	0.40034741,	0.40034751,	0.40034758,	0.40034763,	0.40034766},
            {0.26512123,	0.26493384,	0.26486561,	0.26484750,	0.26484885,	0.26485609,	0.26486405,	0.26487079,	0.26487604,	0.26487993,	0.26488271,	0.26488466,	0.26488603,	0.26488697,	0.26488762,	0.26488806,	0.26488836,	0.26488857,	0.26488871,	0.26488881,	0.26488888,	0.26488892,	0.26488895,	0.26488897,	0.26488899},
            {0.17233896,	0.17206060,	0.17192599,	0.17186017,	0.17182821,	0.17181245,	0.17180441,	0.17180028,	0.17179804,	0.17179679,	0.17179608,	0.17179565,	0.17179539,	0.17179522,	0.17179511,	0.17179504,	0.17179500,	0.17179496,	0.17179494,	0.17179493,	0.17179492,	0.17179491,	0.17179491,	0.17179491,	0.17179490},
            {0.11014997,	0.10979167,	0.10959935,	0.10949230,	0.10943167,	0.10939617,	0.10937442,	0.10936098,	0.10935234,	0.10934670,	0.10934299,	0.10934053,	0.10933887,	0.10933776,	0.10933701,	0.10933650,	0.10933615,	0.10933592,	0.10933576,	0.10933565,	0.10933558,	0.10933552,	0.10933549,	0.10933547,	0.10933545},
            {0.06943613,	0.06900979,	0.06876877,	0.06862712,	0.06854251,	0.06849053,	0.06845735,	0.06843616,	0.06842218,	0.06841289,	0.06840670,	0.06840254,	0.06839974,	0.06839784,	0.06839655,	0.06839567,	0.06839508,	0.06839467,	0.06839440,	0.06839421,	0.06839408,	0.06839399,	0.06839394,	0.06839390,	0.06839387},
            {0.04338941,	0.04290705,	0.04262620,	0.04245639,	0.04235231,	0.04228697,	0.04224455,	0.04221709,	0.04219881,	0.04218656,	0.04217836,	0.04217284,	0.04216910,	0.04216657,	0.04216484,	0.04216367,	0.04216288,	0.04216233,	0.04216197,	0.04216171,	0.04216154,	0.04216143,	0.04216135,	0.04216129,	0.04216126},
            {0.02703180,	0.02650464,	0.02619213,	0.02600001,	0.02588054,	0.02580466,	0.02575495,	0.02572254,	0.02570087,	0.02568630,	0.02567652,	0.02566993,	0.02566545,	0.02566242,	0.02566035,	0.02565895,	0.02565800,	0.02565735,	0.02565690,	0.02565660,	0.02565640,	0.02565626,	0.02565616,	0.02565610,	0.02565605},
            {0.01692888,	0.01636681,	0.01602977,	0.01582039,	0.01568905,	0.01560505,	0.01554972,	0.01551352,	0.01548923,	0.01547288,	0.01546189,	0.01545446,	0.01544942,	0.01544600,	0.01544368,	0.01544210,	0.01544102,	0.01544029,	0.01543979,	0.01543945,	0.01543922,	0.01543906,	0.01543895,	0.01543888,	0.01543883},
            {0.01079291,	0.01020422,	0.00984852,	0.00962607,	0.00948574,	0.00939561,	0.00933604,	0.00929697,	0.00927071,	0.00925301,	0.00924110,	0.00923305,	0.00922758,	0.00922387,	0.00922135,	0.00921964,	0.00921847,	0.00921767,	0.00921713,	0.00921676,	0.00921651,	0.00921634,	0.00921623,	0.00921615,	0.00921609},
            {0.00714802,	0.00653942,	0.00616981,	0.00593763,	0.00579063,	0.00569593,	0.00563322,	0.00559202,	0.00556430,	0.00554560,	0.00553301,	0.00552450,	0.00551871,	0.00551479,	0.00551213,	0.00551031,	0.00550907,	0.00550823,	0.00550766,	0.00550727,	0.00550700,	0.00550682,	0.00550670,	0.00550662,	0.00550656},
            {0.00503151,	0.00440828,	0.00402849,	0.00378920,	0.00363733,	0.00353931,	0.00347430,	0.00343155,	0.00340277,	0.00338334,	0.00337026,	0.00336141,	0.00335540,	0.00335132,	0.00334854,	0.00334666,	0.00334537,	0.00334450,	0.00334390,	0.00334349,	0.00334322,	0.00334303,	0.00334290,	0.00334281,	0.00334275},
            {0.00381929,	0.00318551,	0.00279840,	0.00255400,	0.00239863,	0.00229823,	0.00223158,	0.00218771,	0.00215817,	0.00213822,	0.00212478,	0.00211569,	0.00210951,	0.00210532,	0.00210247,	0.00210053,	0.00209921,	0.00209831,	0.00209770,	0.00209728,	0.00209700,	0.00209681,	0.00209668,	0.00209659,	0.00209652},
            {0.00312273,	0.00248146,	0.00208914,	0.00184112,	0.00168327,	0.00158118,	0.00151337,	0.00146872,	0.00143864,	0.00141831,	0.00140463,	0.00139537,	0.00138907,	0.00138480,	0.00138190,	0.00137992,	0.00137858,	0.00137766,	0.00137704,	0.00137661,	0.00137632,	0.00137612,	0.00137599,	0.00137590,	0.00137584},
            {0.00271314,	0.00206660,	0.00167063,	0.00142007,	0.00126048,	0.00115720,	0.00108857,	0.00104337,	0.00101291,	0.00099233,	0.00097846,	0.00096908,	0.00096271,	0.00095838,	0.00095544,	0.00095344,	0.00095207,	0.00095114,	0.00095051,	0.00095008,	0.00094979,	0.00094959,	0.00094945,	0.00094936,	0.00094930},
            {0.00246214,	0.00181191,	0.00141339,	0.00116105,	0.00100024,	0.00089614,	0.00082694,	0.00078135,	0.00075063,	0.00072986,	0.00071588,	0.00070641,	0.00069998,	0.00069562,	0.00069265,	0.00069063,	0.00068925,	0.00068832,	0.00068768,	0.00068724,	0.00068695,	0.00068675,	0.00068661,	0.00068652,	0.00068645},
            {0.00229980,	0.00164699,	0.00124669,	0.00099312,	0.00083147,	0.00072679,	0.00065719,	0.00061134,	0.00058043,	0.00055954,	0.00054547,	0.00053595,	0.00052948,	0.00052509,	0.00052210,	0.00052006,	0.00051868,	0.00051774,	0.00051710,	0.00051666,	0.00051636,	0.00051616,	0.00051602,	0.00051593,	0.00051586},
            {0.00218849,	0.00153390,	0.00113237,	0.00087793,	0.00071569,	0.00061062,	0.00054074,	0.00049470,	0.00046367,	0.00044269,	0.00042856,	0.00041900,	0.00041250,	0.00040809,	0.00040509,	0.00040305,	0.00040166,	0.00040071,	0.00040006,	0.00039963,	0.00039933,	0.00039912,	0.00039898,	0.00039889,	0.00039883}
            };
        // holesize = 9-7/8", 25 x 25 table
        private static double[,] bc2TableH12P = {
            {102.15518495,	102.14053559,	102.13189052,	102.13082356,	102.13382952,	102.13800558,	102.14199268,	102.14522575,	102.14770203,	102.14951914,	102.15081115,	102.15171728,	102.15234800,	102.15278281,	102.15308196,	102.15328709,	102.15342741,	102.15352325,	102.15358869,	102.15363332,	102.15366376,	102.15368450,	102.15369865,	102.15370828,	102.15371485},
            {84.19721974,	84.20086136,	84.20379695,	84.20918151,	84.21555175,	84.22146643,	84.22637697,	84.23010422,	84.23285847,	84.23483706,	84.23622548,	84.23719108,	84.23785951,	84.23831865,	84.23863379,	84.23884952,	84.23899692,	84.23909753,	84.23916619,	84.23921300,	84.23924492,	84.23926667,	84.23928150,	84.23929160,	84.23929848},
            {69.00000436,	69.01810081,	69.03111703,	69.04266521,	69.05258049,	69.06052786,	69.06664121,	69.07108504,	69.07428485,	69.07654637,	69.07811679,	69.07920149,	69.07994898,	69.08046086,	69.08081147,	69.08105116,	69.08121478,	69.08132638,	69.08140252,	69.08145441,	69.08148978,	69.08151389,	69.08153031,	69.08154151,	69.08154913},
            {56.50253289,	56.53165878,	56.55286633,	56.56969293,	56.58279269,	56.59264757,	56.59993472,	56.60510179,	56.60876381,	56.61132527,	56.61309180,	56.61430642,	56.61514086,	56.61571112,	56.61610117,	56.61636757,	56.61654930,	56.61667321,	56.61675771,	56.61681529,	56.61685454,	56.61688128,	56.61689951,	56.61691192,	56.61692038},
            {46.18461456,	46.22217982,	46.24993158,	46.27111421,	46.28691391,	46.29842352,	46.30674865,	46.31256533,	46.31664760,	46.31948431,	46.32143204,	46.32276727,	46.32368274,	46.32430752,	46.32473446,	46.32502588,	46.32522460,	46.32536004,	46.32545239,	46.32551532,	46.32555820,	46.32558742,	46.32560733,	46.32562090,	46.32563014},
            {37.64574207,	37.68981617,	37.72278414,	37.74752076,	37.76556489,	37.77847138,	37.78768389,	37.79406154,	37.79850952,	37.80158715,	37.80369414,	37.80513572,	37.80612277,	37.80679579,	37.80725541,	37.80756901,	37.80778278,	37.80792846,	37.80802778,	37.80809544,	37.80814155,	37.80817297,	37.80819438,	37.80820897,	37.80821890},
            {30.55601765,	30.60522771,	30.64242004,	30.67008981,	30.69001541,	30.70410829,	30.71408261,	30.72094601,	30.72571275,	30.72900139,	30.73124839,	30.73278367,	30.73383392,	30.73454958,	30.73503812,	30.73537134,	30.73559845,	30.73575320,	30.73585869,	30.73593055,	30.73597952,	30.73601289,	30.73603562,	30.73605111,	30.73606166},
            {24.68834862,	24.74171088,	24.78238495,	24.81251045,	24.83403317,	24.84914523,	24.85978056,	24.86706879,	24.87211601,	24.87559117,	24.87796233,	24.87958091,	24.88068743,	24.88144110,	24.88195543,	24.88230617,	24.88254519,	24.88270803,	24.88281903,	24.88289465,	24.88294618,	24.88298128,	24.88300520,	24.88302150,	24.88303260},
            {19.80867079,	19.86552950,	19.90917015,	19.94141465,	19.96433269,	19.98034515,	19.99156999,	19.99923997,	20.00454069,	20.00818516,	20.01066936,	20.01236396,	20.01352190,	20.01431034,	20.01484829,	20.01521508,	20.01546501,	20.01563528,	20.01575133,	20.01583038,	20.01588426,	20.01592096,	20.01594596,	20.01596300,	20.01597461},
            {15.76808620,	15.82800935,	15.87425540,	15.90837690,	15.93254360,	15.94936973,	15.96113179,	15.96915204,	15.97468656,	15.97848776,	15.98107691,	15.98284221,	15.98404805,	15.98486891,	15.98542888,	15.98581065,	15.98607077,	15.98624797,	15.98636874,	15.98645101,	15.98650707,	15.98654526,	15.98657128,	15.98658901,	15.98660109},
            {12.43098265,	12.49370210,	12.54230505,	12.57812992,	12.60343746,	12.62101239,	12.63327206,	12.64161844,	12.64737153,	12.65131969,	12.65400746,	12.65583930,	12.65709026,	12.65794169,	12.65852244,	12.65891834,	12.65918807,	12.65937181,	12.65949704,	12.65958235,	12.65964047,	12.65968007,	12.65970705,	12.65972543,	12.65973796},
            {9.68730212,	9.75264151,	9.80341387,	9.84080278,	9.86716059,	9.88542769,	9.89814915,	9.90679921,	9.91275634,	9.91684198,	9.91962212,	9.92151634,	9.92280964,	9.92368976,	9.92429003,	9.92469920,	9.92497796,	9.92516785,	9.92529727,	9.92538542,	9.92544549,	9.92548641,	9.92551429,	9.92553329,	9.92554623},
            {7.44788278,	7.51569383,	7.56846517,	7.60728485,	7.63460220,	7.65350221,	7.66664656,	7.67557512,	7.68171959,	7.68593157,	7.68879666,	7.69074828,	7.69208055,	7.69298708,	7.69360532,	7.69402671,	7.69431380,	7.69450935,	7.69464262,	7.69473339,	7.69479525,	7.69483739,	7.69486610,	7.69488566,	7.69489899},
            {5.64009983,	5.71021413,	5.76480001,	5.80490455,	5.83307968,	5.85254442,	5.86606583,	5.87524266,	5.88155414,	5.88587874,	5.88881957,	5.89082237,	5.89218939,	5.89311947,	5.89375372,	5.89418602,	5.89448052,	5.89468112,	5.89481783,	5.89491095,	5.89497440,	5.89501763,	5.89504708,	5.89506714,	5.89508081},
            {4.19767985,	4.26988989,	4.32608314,	4.36731110,	4.39623091,	4.41618393,	4.43003054,	4.43942115,	4.44587630,	4.45029772,	4.45330362,	4.45535039,	4.45674724,	4.45769755,	4.45834556,	4.45878721,	4.45908808,	4.45929301,	4.45943267,	4.45952780,	4.45959262,	4.45963678,	4.45966687,	4.45968737,	4.45970133},
            {3.06374645,	3.13780125,	3.19537273,	3.23755000,	3.26709346,	3.28745301,	3.30156930,	3.31113672,	3.31771046,	3.32221169,	3.32527120,	3.32735415,	3.32877556,	3.32974250,	3.33040182,	3.33085117,	3.33115728,	3.33136577,	3.33150786,	3.33160464,	3.33167059,	3.33171551,	3.33174612,	3.33176698,	3.33178118},
            {2.18580122,	2.26142227,	2.32013473,	2.36308583,	2.39313236,	2.41381743,	2.42814854,	2.43785627,	2.44452387,	2.44908817,	2.45218997,	2.45430146,	2.45574220,	2.45672225,	2.45739048,	2.45784589,	2.45815611,	2.45836741,	2.45851141,	2.45860949,	2.45867632,	2.45872185,	2.45875287,	2.45877401,	2.45878841},
            {1.51692441,	1.59382747,	1.65345178,	1.69701146,	1.72744907,	1.74838505,	1.76288070,	1.77269541,	1.77943435,	1.78404646,	1.78718028,	1.78931333,	1.79076870,	1.79175864,	1.79243359,	1.79289357,	1.79320690,	1.79342032,	1.79356576,	1.79366482,	1.79373232,	1.79377830,	1.79380963,	1.79383098,	1.79384552},
            {1.01504070,	1.09295946,	1.15329009,	1.19731358,	1.22804556,	1.24916861,	1.26378607,	1.27367954,	1.28047080,	1.28511788,	1.28827506,	1.29042384,	1.29188985,	1.29288699,	1.29356683,	1.29403014,	1.29434574,	1.29456069,	1.29470717,	1.29480695,	1.29487493,	1.29492125,	1.29495281,	1.29497430,	1.29498895},
            {0.64343544,	0.72213646,	0.78299942,	0.82736668,	0.85831394,	0.87957236,	0.89427722,	0.90422687,	0.91105527,	0.91572709,	0.91890076,	0.92106063,	0.92253413,	0.92353633,	0.92421961,	0.92468525,	0.92500244,	0.92521847,	0.92536569,	0.92546596,	0.92553429,	0.92558084,	0.92561255,	0.92563416,	0.92564888},
            {0.37151632,	0.45080357,	0.51205698,	0.55667199,	0.58777211,	0.60912547,	0.62389104,	0.63387940,	0.64073325,	0.64542196,	0.64860686,	0.65077424,	0.65225282,	0.65325846,	0.65394407,	0.65441129,	0.65472955,	0.65494631,	0.65509403,	0.65519464,	0.65526320,	0.65530990,	0.65534172,	0.65536340,	0.65537817},
            {0.17497699,	0.25469165,	0.31622375,	0.36101235,	0.39221782,	0.41363571,	0.42844205,	0.43845618,	0.44532686,	0.45002667,	0.45321893,	0.45539123,	0.45687312,	0.45788099,	0.45856812,	0.45903637,	0.45935532,	0.45957256,	0.45972060,	0.45982144,	0.45989014,	0.45993695,	0.45996884,	0.45999057,	0.46000537},
            {0.03470789,	0.11472691,	0.17645355,	0.22136111,	0.25263756,	0.27409826,	0.28893132,	0.29896215,	0.30584365,	0.31055056,	0.31374750,	0.31592292,	0.31740691,	0.31841620,	0.31910427,	0.31957318,	0.31989257,	0.32011011,	0.32025835,	0.32035933,	0.32042813,	0.32047500,	0.32050693,	0.32052869,	0.32054351},
            {-0.06427366,	0.01595874,	0.07781943,	0.12280761,	0.15413139,	0.17562022,	0.19047060,	0.20051216,	0.20740054,	0.21211194,	0.21531182,	0.21748920,	0.21897450,	0.21998467,	0.22067334,	0.22114265,	0.22146232,	0.22168004,	0.22182841,	0.22192947,	0.22199833,	0.22204524,	0.22207720,	0.22209898,	0.22211381},
            {-0.13351508,	-0.05313413,	0.00881862,	0.05386142,	0.08521684,	0.10672425,	0.12158593,	0.13163442,	0.13852722,	0.14324148,	0.14644323,	0.14862185,	0.15010798,	0.15111870,	0.15180775,	0.15227731,	0.15259716,	0.15281500,	0.15296345,	0.15306456,	0.15313346,	0.15318039,	0.15321237,	0.15323416,	0.15324900}
            };
        private static double[,] bc2TableH12A = {
            {13.73388265,	13.73737165,	13.74227093,	13.74688483,	13.75051503,	13.75315720,	13.75503746,	13.75632783,	13.75721977,	13.75783229,	13.75824923,	13.75853330,	13.75872722,	13.75885916,	13.75894914,	13.75901047,	13.75905224,	13.75908070,	13.75910009,	13.75911330,	13.75912231,	13.75912844,	13.75913262,	13.75913546,	13.75913740},
            {11.07831478,	11.08174501,	11.08577524,	11.08944073,	11.09229963,	11.09437567,	11.09585230,	11.09686566,	11.09756621,	11.09804736,	11.09837491,	11.09859809,	11.09875045,	11.09885412,	11.09892482,	11.09897301,	11.09900584,	11.09902820,	11.09904344,	11.09905382,	11.09906089,	11.09906571,	11.09906899,	11.09907123,	11.09907275},
            {8.84643380,	8.85021350,	8.85382387,	8.85688998,	8.85921580,	8.86088198,	8.86205809,	8.86286146,	8.86341518,	8.86379475,	8.86405280,	8.86422846,	8.86434832,	8.86442984,	8.86448542,	8.86452329,	8.86454909,	8.86456666,	8.86457864,	8.86458679,	8.86459235,	8.86459614,	8.86459872,	8.86460047,	8.86460167},
            {7.02782195,	7.03207978,	7.03551334,	7.03820292,	7.04016302,	7.04153652,	7.04249311,	7.04314093,	7.04358491,	7.04388809,	7.04409367,	7.04423338,	7.04432859,	7.04439329,	7.04443738,	7.04446742,	7.04448787,	7.04450179,	7.04451128,	7.04451775,	7.04452215,	7.04452515,	7.04452720,	7.04452859,	7.04452954},
            {5.54476916,	5.54951736,	5.55289950,	5.55534841,	5.55705312,	5.55821491,	5.55900974,	5.55954167,	5.55990333,	5.56014895,	5.56031488,	5.56042736,	5.56050388,	5.56055582,	5.56059118,	5.56061526,	5.56063165,	5.56064281,	5.56065041,	5.56065559,	5.56065911,	5.56066152,	5.56066315,	5.56066427,	5.56066503},
            {4.33743347,	4.34265116,	4.34605574,	4.34835603,	4.34988452,	4.35089466,	4.35157147,	4.35201795,	4.35231854,	4.35252128,	4.35265761,	4.35274971,	4.35281223,	4.35285460,	4.35288342,	4.35290303,	4.35291637,	4.35292545,	4.35293164,	4.35293585,	4.35293871,	4.35294067,	4.35294200,	4.35294291,	4.35294352},
            {3.35646844,	3.36212791,	3.36560113,	3.36781702,	3.36922668,	3.37012960,	3.37072117,	3.37110523,	3.37136088,	3.37153195,	3.37164633,	3.37172331,	3.37177543,	3.37181068,	3.37183463,	3.37185092,	3.37186199,	3.37186952,	3.37187465,	3.37187814,	3.37188051,	3.37188213,	3.37188324,	3.37188399,	3.37188450},
            {2.56728526,	2.57335525,	2.57692476,	2.57910086,	2.58043325,	2.58126177,	2.58179257,	2.58213150,	2.58235441,	2.58250227,	2.58260053,	2.58266638,	2.58271082,	2.58274083,	2.58276118,	2.58277501,	2.58278440,	2.58279079,	2.58279513,	2.58279809,	2.58280011,	2.58280148,	2.58280241,	2.58280305,	2.58280349},
            {1.93453407,	1.94098621,	1.94466789,	1.94683421,	1.94811827,	1.94889560,	1.94938311,	1.94968931,	1.94988823,	1.95001900,	1.95010533,	1.95016293,	1.95020168,	1.95022778,	1.95024546,	1.95025745,	1.95026559,	1.95027113,	1.95027489,	1.95027746,	1.95027920,	1.95028039,	1.95028120,	1.95028175,	1.95028213},
            {1.43418389,	1.44098712,	1.44478566,	1.44696000,	1.44821453,	1.44895625,	1.44941236,	1.44969437,	1.44987537,	1.44999328,	1.45007061,	1.45012196,	1.45015639,	1.45017952,	1.45019517,	1.45020577,	1.45021297,	1.45021785,	1.45022118,	1.45022344,	1.45022498,	1.45022603,	1.45022674,	1.45022723,	1.45022756},
            {1.04370740,	1.05082530,	1.05473443,	1.05692341,	1.05815803,	1.05887290,	1.05930458,	1.05956750,	1.05973425,	1.05984189,	1.05991201,	1.05995834,	1.05998929,	1.06001005,	1.06002406,	1.06003354,	1.06003997,	1.06004433,	1.06004730,	1.06004932,	1.06005069,	1.06005163,	1.06005227,	1.06005270,	1.06005300},
            {0.74378353,	0.75117233,	0.75517578,	0.75737664,	0.75859360,	0.75928493,	0.75969525,	0.75994149,	0.76009579,	0.76019445,	0.76025827,	0.76030021,	0.76032814,	0.76034681,	0.76035939,	0.76036789,	0.76037365,	0.76037756,	0.76038021,	0.76038202,	0.76038325,	0.76038409,	0.76038466,	0.76038504,	0.76038531},
            {0.51777186,	0.52538117,	0.52945520,	0.53165858,	0.53285500,	0.53352242,	0.53391183,	0.53414198,	0.53428438,	0.53437450,	0.53443234,	0.53447013,	0.53449518,	0.53451188,	0.53452311,	0.53453069,	0.53453582,	0.53453929,	0.53454166,	0.53454326,	0.53454436,	0.53454510,	0.53454561,	0.53454595,	0.53454618},
            {0.35130063,	0.35907655,	0.36319373,	0.36538699,	0.36655748,	0.36719878,	0.36756642,	0.36778021,	0.36791064,	0.36799224,	0.36804414,	0.36807781,	0.36810003,	0.36811478,	0.36812468,	0.36813134,	0.36813585,	0.36813890,	0.36814098,	0.36814239,	0.36814334,	0.36814399,	0.36814444,	0.36814474,	0.36814495},
            {0.23147804,	0.23936825,	0.24350176,	0.24567226,	0.24681122,	0.24742400,	0.24776884,	0.24796586,	0.24808418,	0.24815721,	0.24820316,	0.24823273,	0.24825212,	0.24826494,	0.24827351,	0.24827927,	0.24828316,	0.24828579,	0.24828758,	0.24828879,	0.24828961,	0.24829017,	0.24829056,	0.24829082,	0.24829099},
            {0.14741182,	0.15536999,	0.15949705,	0.16163474,	0.16273817,	0.16332104,	0.16364274,	0.16382302,	0.16392936,	0.16399398,	0.16403412,	0.16405968,	0.16407632,	0.16408726,	0.16409454,	0.16409942,	0.16410271,	0.16410493,	0.16410644,	0.16410746,	0.16410816,	0.16410863,	0.16410895,	0.16410917,	0.16410932},
            {0.08990286,	0.09789197,	0.10199605,	0.10409484,	0.10516126,	0.10571441,	0.10601366,	0.10617791,	0.10627287,	0.10632954,	0.10636419,	0.10638600,	0.10640005,	0.10640922,	0.10641530,	0.10641935,	0.10642208,	0.10642392,	0.10642516,	0.10642601,	0.10642658,	0.10642697,	0.10642724,	0.10642742,	0.10642754},
            {0.05152869,	0.05952238,	0.06359384,	0.06565191,	0.06668244,	0.06720770,	0.06748623,	0.06763584,	0.06772048,	0.06776995,	0.06779966,	0.06781808,	0.06782980,	0.06783739,	0.06784238,	0.06784570,	0.06784792,	0.06784941,	0.06785042,	0.06785111,	0.06785157,	0.06785189,	0.06785210,	0.06785225,	0.06785235},
            {0.02647321,	0.03445511,	0.03849031,	0.04050936,	0.04150714,	0.04200754,	0.04226783,	0.04240464,	0.04248030,	0.04252355,	0.04254898,	0.04256446,	0.04257418,	0.04258040,	0.04258446,	0.04258714,	0.04258892,	0.04259012,	0.04259093,	0.04259148,	0.04259185,	0.04259210,	0.04259227,	0.04259239,	0.04259247},
            {0.01043896,	0.01840044,	0.02239999,	0.02438390,	0.02535318,	0.02583232,	0.02607717,	0.02620322,	0.02627135,	0.02630938,	0.02633124,	0.02634428,	0.02635233,	0.02635740,	0.02636068,	0.02636283,	0.02636426,	0.02636521,	0.02636585,	0.02636628,	0.02636657,	0.02636677,	0.02636691,	0.02636700,	0.02636706},
            {0.00042052,	0.00835836,	0.01232545,	0.01427921,	0.01522468,	0.01568628,	0.01591849,	0.01603578,	0.01609780,	0.01613161,	0.01615058,	0.01616165,	0.01616834,	0.01617250,	0.01617515,	0.01617687,	0.01617800,	0.01617875,	0.01617926,	0.01617960,	0.01617983,	0.01617998,	0.01618009,	0.01618016,	0.01618021},
            {-0.00566270,	0.00225202,	0.00619134,	0.00812037,	0.00904668,	0.00949433,	0.00971656,	0.00982695,	0.00988418,	0.00991467,	0.00993138,	0.00994090,	0.00994654,	0.00994998,	0.00995214,	0.00995352,	0.00995443,	0.00995502,	0.00995542,	0.00995569,	0.00995587,	0.00995599,	0.00995607,	0.00995613,	0.00995617},
            {-0.00926775,	-0.00137337,	0.00254345,	0.00445305,	0.00536453,	0.00580146,	0.00601607,	0.00612120,	0.00617478,	0.00620276,	0.00621776,	0.00622611,	0.00623095,	0.00623384,	0.00623562,	0.00623676,	0.00623749,	0.00623797,	0.00623828,	0.00623850,	0.00623864,	0.00623874,	0.00623880,	0.00623885,	0.00623888},
            {-0.01138449,	-0.00350669,	0.00039274,	0.00228762,	0.00318798,	0.00361694,	0.00382588,	0.00392712,	0.00397800,	0.00400413,	0.00401786,	0.00402535,	0.00402960,	0.00403209,	0.00403360,	0.00403454,	0.00403515,	0.00403554,	0.00403580,	0.00403597,	0.00403609,	0.00403616,	0.00403622,	0.00403625,	0.00403628},
            {-0.01264254,	-0.00477751,	-0.00089107,	0.00099297,	0.00188520,	0.00230835,	0.00251319,	0.00261161,	0.00266054,	0.00268533,	0.00269814,	0.00270501,	0.00270883,	0.00271103,	0.00271234,	0.00271315,	0.00271366,	0.00271399,	0.00271421,	0.00271435,	0.00271445,	0.00271451,	0.00271456,	0.00271459,	0.00271461}
            };
        private static double[,] bc2TableH34P = {
            {101.52428213,	101.36323415,	101.23804011,	101.15686810,	101.10864561,	101.08058471,	101.06392485,	101.05403198,	101.04791926,	101.04406458,	101.04160095,	101.03999699,	101.03893682,	101.03823165,	101.03775828,	101.03743914,	101.03722336,	101.03707713,	101.03697783,	101.03691036,	101.03686445,	101.03683322,	101.03681195,	101.03679747,	101.03678761},
            {83.40499654,	83.29858151,	83.20684239,	83.14447846,	83.10636162,	83.08373952,	83.07010554,	83.06191280,	83.05680301,	83.05355718,	83.05147116,	83.05010749,	83.04920349,	83.04860091,	83.04819582,	83.04792243,	83.04773745,	83.04761204,	83.04752685,	83.04746894,	83.04742954,	83.04740273,	83.04738447,	83.04737204,	83.04736358},
            {68.03416077,	67.97219392,	67.91000538,	67.86560326,	67.83794845,	67.82144411,	67.81150679,	67.80555940,	67.80186873,	67.79953597,	67.79804318,	67.79707067,	67.79642765,	67.79599986,	67.79571266,	67.79551903,	67.79538811,	67.79529938,	67.79523913,	67.79519819,	67.79517033,	67.79515138,	67.79513848,	67.79512969,	67.79512371},
            {55.36601685,	55.33916432,	55.30166965,	55.27299800,	55.25490501,	55.24421282,	55.23790963,	55.23423421,	55.23201305,	55.23064286,	55.22978390,	55.22923337,	55.22887387,	55.22863688,	55.22847883,	55.22837276,	55.22830127,	55.22825294,	55.22822017,	55.22819793,	55.22818280,	55.22817252,	55.22816552,	55.22816075,	55.22815751},
            {44.88833040,	44.88961629,	44.87267883,	44.85749864,	44.84781751,	44.84235079,	44.83937488,	44.83781030,	44.83696998,	44.83651203,	44.83625750,	44.83611119,	44.83602412,	44.83597087,	44.83593736,	44.83591583,	44.83590178,	44.83589249,	44.83588629,	44.83588213,	44.83587932,	44.83587742,	44.83587614,	44.83587526,	44.83587467},
            {36.20699471,	36.23120705,	36.23143949,	36.22774630,	36.22534341,	36.22445924,	36.22443364,	36.22475718,	36.22516023,	36.22552777,	36.22582216,	36.22604386,	36.22620526,	36.22631980,	36.22640013,	36.22645591,	36.22649440,	36.22652084,	36.22653896,	36.22655136,	36.22655983,	36.22656560,	36.22656955,	36.22657223,	36.22657407},
            {28.99967347,	29.04292586,	29.05762335,	29.06372493,	29.06759338,	29.07069310,	29.07325122,	29.07523789,	29.07674096,	29.07784119,	29.07862393,	29.07917360,	29.07955668,	29.07982104,	29.08000307,	29.08012795,	29.08021341,	29.08027179,	29.08031167,	29.08033887,	29.08035742,	29.08037006,	29.08037868,	29.08038456,	29.08038856},
            {23.04892468,	23.10819667,	23.13513284,	23.14957750,	23.15882345,	23.16535979,	23.17015808,	23.17359259,	23.17605626,	23.17779781,	23.17900870,	23.17984624,	23.18042407,	23.18082013,	23.18109158,	23.18127725,	23.18140403,	23.18149052,	23.18154954,	23.18158976,	23.18161719,	23.18163588,	23.18164861,	23.18165729,	23.18166321},
            {18.12842930,	18.20143789,	18.23884982,	18.26045262,	18.27432922,	18.28383615,	18.29057743,	18.29527127,	18.29857230,	18.30087378,	18.30245894,	18.30354834,	18.30429665,	18.30480804,	18.30515783,	18.30539674,	18.30555974,	18.30567087,	18.30574665,	18.30579830,	18.30583350,	18.30585749,	18.30587383,	18.30588497,	18.30589256},
            {14.09507794,	14.17993107,	14.22630531,	14.25402389,	14.27186099,	14.28391336,	14.29232283,	14.29809973,	14.30212190,	14.30490612,	14.30681420,	14.30812101,	14.30901655,	14.30962756,	14.31004504,	14.31032997,	14.31052426,	14.31065667,	14.31074696,	14.31080847,	14.31085040,	14.31087896,	14.31089843,	14.31091169,	14.31092073},
            {10.81476329,	10.90984236,	10.96385837,	10.99676815,	11.01796259,	11.03217283,	11.04199725,	11.04869341,	11.05332801,	11.05652240,	11.05870495,	11.06019661,	11.06121735,	11.06191309,	11.06238814,	11.06271222,	11.06293312,	11.06308365,	11.06318627,	11.06325618,	11.06330382,	11.06333628,	11.06335840,	11.06337347,	11.06338374},
            {8.17387069,	8.27771666,	8.33818207,	8.37544181,	8.39943969,	8.41544868,	8.42645159,	8.43391308,	8.43905747,	8.44259324,	8.44500423,	8.44664974,	8.44777467,	8.44854094,	8.44906390,	8.44942055,	8.44966360,	8.44982921,	8.44994209,	8.45001899,	8.45007139,	8.45010709,	8.45013142,	8.45014799,	8.45015928},
            {6.07452125,	6.18577042,	6.25158631,	6.29242133,	6.31871078,	6.33618512,	6.34814596,	6.35622863,	6.36178639,	6.36559880,	6.36819483,	6.36996491,	6.37117420,	6.37199755,	6.37255929,	6.37294230,	6.37320329,	6.37338109,	6.37350228,	6.37358483,	6.37364109,	6.37367941,	6.37370552,	6.37372332,	6.37373544},
            {4.43127446,	4.54863747,	4.61878958,	4.66249032,	4.69060329,	4.70923787,	4.72195452,	4.73052610,	4.73640864,	4.74043814,	4.74317924,	4.74504694,	4.74632231,	4.74719035,	4.74778246,	4.74818611,	4.74846113,	4.74864848,	4.74877617,	4.74886314,	4.74892241,	4.74896279,	4.74899030,	4.74900905,	4.74902182},
            {3.16372263,	3.28601443,	3.35959558,	3.40553460,	3.43505932,	3.45458637,	3.46788165,	3.47682621,	3.48295590,	3.48715030,	3.49000147,	3.49194316,	3.49326858,	3.49417047,	3.49478556,	3.49520483,	3.49549048,	3.49568505,	3.49581766,	3.49590798,	3.49596953,	3.49601147,	3.49604004,	3.49605950,	3.49607276},
            {2.20162106,	2.32778189,	2.40400338,	2.45164287,	2.48222927,	2.50242225,	2.51614669,	2.52536665,	2.53167824,	2.53599372,	2.53892556,	2.54092142,	2.54228346,	2.54321010,	2.54384199,	2.54427268,	2.54456608,	2.54476593,	2.54490213,	2.54499490,	2.54505812,	2.54510119,	2.54513053,	2.54515052,	2.54516414},
            {1.48213030,	1.61125268,	1.68945715,	1.73835571,	1.76971928,	1.79039531,	1.80442883,	1.81384605,	1.82028739,	1.82468899,	1.82767809,	1.82971235,	1.83110032,	1.83204446,	1.83268823,	1.83312699,	1.83342587,	1.83362945,	1.83376819,	1.83386269,	1.83392708,	1.83397095,	1.83400084,	1.83402120,	1.83403507},
            {0.95170149,	1.08303804,	1.16269789,	1.21250700,	1.24442567,	1.26544319,	1.27969341,	1.28924803,	1.29577932,	1.30024040,	1.30326895,	1.30532961,	1.30673538,	1.30769155,	1.30834346,	1.30878775,	1.30909039,	1.30929652,	1.30943700,	1.30953268,	1.30959788,	1.30964230,	1.30967256,	1.30969318,	1.30970722},
            {0.56553035,	0.69848995,	0.77919791,	0.82965302,	0.86196040,	0.88321437,	0.89761324,	0.90726143,	0.91385362,	0.91835480,	0.92140988,	0.92348825,	0.92490594,	0.92587014,	0.92652750,	0.92697549,	0.92728064,	0.92748848,	0.92763012,	0.92772659,	0.92779233,	0.92783711,	0.92786762,	0.92788841,	0.92790257},
            {0.28731400,	0.42144449,	0.50289586,	0.55380235,	0.58637762,	0.60779257,	0.62229161,	0.63200232,	0.63863495,	0.64316263,	0.64623516,	0.64832516,	0.64975068,	0.65072014,	0.65138106,	0.65183146,	0.65213825,	0.65234721,	0.65248961,	0.65258660,	0.65265269,	0.65269771,	0.65272838,	0.65274928,	0.65276352},
            {0.08861500,	0.22357827,	0.30554970,	0.35676712,	0.38952421,	0.41104699,	0.42561233,	0.43536402,	0.44202295,	0.44656777,	0.44965154,	0.45174901,	0.45317953,	0.45415236,	0.45481556,	0.45526750,	0.45557534,	0.45578501,	0.45592789,	0.45602521,	0.45609152,	0.45613670,	0.45616747,	0.45618844,	0.45620273},
            {-0.05208835,	0.08345896,	0.16578924,	0.21721781,	0.25009646,	0.27169023,	0.28629865,	0.29607667,	0.30275234,	0.30730799,	0.31039883,	0.31250097,	0.31393462,	0.31490955,	0.31557417,	0.31602707,	0.31633556,	0.31654567,	0.31668885,	0.31678637,	0.31685282,	0.31689809,	0.31692894,	0.31694995,	0.31696426},
            {-0.15088760,	-0.01493557,	0.06763961,	0.11921004,	0.15216905,	0.17380902,	0.18844506,	0.19823974,	0.20492589,	0.20948827,	0.21258348,	0.21468849,	0.21612406,	0.21710027,	0.21776575,	0.21821923,	0.21852812,	0.21873850,	0.21888186,	0.21897951,	0.21904604,	0.21909137,	0.21912225,	0.21914329,	0.21915763},
            {-0.21974761,	-0.08351724,	-0.00077586,	0.05088949,	0.08390145,	0.10557141,	0.12022511,	0.13003031,	0.13672301,	0.14128955,	0.14438744,	0.14649421,	0.14793094,	0.14890793,	0.14957393,	0.15002777,	0.15033690,	0.15054744,	0.15069091,	0.15078864,	0.15085522,	0.15090059,	0.15093149,	0.15095255,	0.15096689},
            {-0.26746824,	-0.13104699,	-0.04819281,	0.00353622,	0.03658327,	0.05827283,	0.07293794,	0.08274985,	0.08944668,	0.09401583,	0.09711538,	0.09922324,	0.10066069,	0.10163816,	0.10230449,	0.10275854,	0.10306782,	0.10327845,	0.10342200,	0.10351977,	0.10358638,	0.10363177,	0.10366269,	0.10368375,	0.10369811}
            };
        private static double[,] bc2TableH34A = {
            {12.82031701,	12.81634694,	12.82308162,	12.83277859,	12.84168587,	12.84872629,	12.85399816,	12.85773859,	12.86038215,	12.86222520,	12.86349268,	12.86436227,	12.86495872,	12.86536586,	12.86564412,	12.86583406,	12.86596359,	12.86605188,	12.86611208,	12.86615309,	12.86618105,	12.86620009,	12.86621307,	12.86622191,	12.86622794},
            {10.20795427,	10.20277789,	10.20651410,	10.21323637,	10.21977703,	10.22508534,	10.22911905,	10.23200655,	10.23405877,	10.23549481,	10.23648478,	10.23716508,	10.23763219,	10.23795129,	10.23816948,	10.23831847,	10.23842009,	10.23848937,	10.23853661,	10.23856880,	10.23859074,	10.23860569,	10.23861588,	10.23862282,	10.23862755},
            {8.02366997,	8.01877905,	8.02092490,	8.02574322,	8.03065870,	8.03473308,	8.03786513,	8.04012279,	8.04173436,	8.04286523,	8.04364628,	8.04418367,	8.04455297,	8.04480539,	8.04497805,	8.04509598,	8.04517643,	8.04523129,	8.04526869,	8.04529418,	8.04531156,	8.04532340,	8.04533147,	8.04533696,	8.04534071},
            {6.25666399,	6.25273005,	6.25411612,	6.25773454,	6.26154441,	6.26474892,	6.26723251,	6.26903161,	6.27031984,	6.27122566,	6.27185210,	6.27228350,	6.27258014,	6.27278297,	6.27292176,	6.27301656,	6.27308125,	6.27312536,	6.27315544,	6.27317594,	6.27318991,	6.27319943,	6.27320592,	6.27321034,	6.27321335},
            {4.82975314,	4.82700829,	4.82807965,	4.83092069,	4.83395486,	4.83652859,	4.83853364,	4.83999084,	4.84103644,	4.84177266,	4.84228228,	4.84263344,	4.84287501,	4.84304023,	4.84315330,	4.84323055,	4.84328326,	4.84331921,	4.84334372,	4.84336043,	4.84337182,	4.84337958,	4.84338487,	4.84338847,	4.84339092},
            {3.68328237,	3.68174371,	3.68273199,	3.68505271,	3.68752520,	3.68962876,	3.69127189,	3.69246832,	3.69332793,	3.69393372,	3.69435330,	3.69464254,	3.69484156,	3.69497770,	3.69507089,	3.69513456,	3.69517801,	3.69520763,	3.69522784,	3.69524161,	3.69525100,	3.69525740,	3.69526176,	3.69526473,	3.69526675},
            {2.76794695,	2.76753175,	2.76854912,	2.77050674,	2.77255848,	2.77430145,	2.77566387,	2.77665677,	2.77737064,	2.77787399,	2.77822275,	2.77846322,	2.77862871,	2.77874194,	2.77881944,	2.77887240,	2.77890854,	2.77893318,	2.77894999,	2.77896145,	2.77896925,	2.77897458,	2.77897820,	2.77898067,	2.77898236},
            {2.04810656,	2.04867847,	2.04976597,	2.05145586,	2.05318132,	2.05464036,	2.05578014,	2.05661098,	2.05720855,	2.05763001,	2.05792209,	2.05812352,	2.05826216,	2.05835702,	2.05842196,	2.05846633,	2.05849661,	2.05851726,	2.05853135,	2.05854095,	2.05854749,	2.05855195,	2.05855499,	2.05855706,	2.05855847},
            {1.48723075,	1.48863373,	1.48978842,	1.49126241,	1.49272125,	1.49394735,	1.49490414,	1.49560163,	1.49610342,	1.49645743,	1.49670282,	1.49687207,	1.49698858,	1.49706830,	1.49712288,	1.49716017,	1.49718562,	1.49720298,	1.49721482,	1.49722289,	1.49722839,	1.49723213,	1.49723469,	1.49723643,	1.49723761},
            {1.05899792,	1.06106284,	1.06225440,	1.06353722,	1.06476730,	1.06579533,	1.06659713,	1.06718191,	1.06760285,	1.06789995,	1.06810597,	1.06824810,	1.06834595,	1.06841291,	1.06845875,	1.06849008,	1.06851147,	1.06852605,	1.06853599,	1.06854277,	1.06854739,	1.06855054,	1.06855269,	1.06855415,	1.06855515},
            {0.73841466,	0.74097317,	0.74215714,	0.74325657,	0.74428112,	0.74513473,	0.74580129,	0.74628820,	0.74663913,	0.74688704,	0.74705906,	0.74717779,	0.74725955,	0.74731552,	0.74735384,	0.74738003,	0.74739790,	0.74741009,	0.74741841,	0.74742408,	0.74742794,	0.74743057,	0.74743237,	0.74743359,	0.74743442},
            {0.50363365,	0.50652820,	0.50765684,	0.50857283,	0.50940722,	0.51010362,	0.51064979,	0.51105017,	0.51133945,	0.51154416,	0.51168637,	0.51178459,	0.51185227,	0.51189861,	0.51193035,	0.51195204,	0.51196685,	0.51197695,	0.51198384,	0.51198854,	0.51199174,	0.51199392,	0.51199541,	0.51199642,	0.51199711},
            {0.33579164,	0.33888466,	0.33991594,	0.34064784,	0.34130490,	0.34185867,	0.34229707,	0.34262057,	0.34285533,	0.34302194,	0.34313789,	0.34321809,	0.34327339,	0.34331128,	0.34333724,	0.34335499,	0.34336711,	0.34337538,	0.34338102,	0.34338486,	0.34338748,	0.34338927,	0.34339049,	0.34339132,	0.34339188},
            {0.21892344,	0.22210424,	0.22300812,	0.22355974,	0.22405347,	0.22447911,	0.22482194,	0.22507777,	0.22526475,	0.22539806,	0.22549112,	0.22555561,	0.22560015,	0.22563069,	0.22565162,	0.22566594,	0.22567572,	0.22568239,	0.22568695,	0.22569005,	0.22569217,	0.22569361,	0.22569459,	0.22569526,	0.22569572},
            {0.13954217,	0.14273035,	0.14349127,	0.14387262,	0.14421936,	0.14453214,	0.14479176,	0.14498905,	0.14513486,	0.14523956,	0.14531299,	0.14536403,	0.14539934,	0.14542359,	0.14544022,	0.14545161,	0.14545939,	0.14546470,	0.14546832,	0.14547079,	0.14547248,	0.14547363,	0.14547441,	0.14547494,	0.14547530},
            {0.08698664,	0.09013069,	0.09074696,	0.09097413,	0.09119267,	0.09140874,	0.09159772,	0.09174562,	0.09185682,	0.09193753,	0.09199451,	0.09203429,	0.09206189,	0.09208088,	0.09209392,	0.09210286,	0.09210897,	0.09211314,	0.09211599,	0.09211793,	0.09211925,	0.09212016,	0.09212077,	0.09212119,	0.09212148},
            {0.05300572,	0.05607841,	0.05655912,	0.05665230,	0.05676259,	0.05689815,	0.05702882,	0.05713613,	0.05721899,	0.05728008,	0.05732363,	0.05735423,	0.05737554,	0.05739025,	0.05740037,	0.05740731,	0.05741206,	0.05741530,	0.05741752,	0.05741903,	0.05742006,	0.05742076,	0.05742124,	0.05742157,	0.05742179},
            {0.03151825,	0.03451044,	0.03487160,	0.03485276,	0.03487455,	0.03494505,	0.03502890,	0.03510376,	0.03516401,	0.03520948,	0.03524236,	0.03526565,	0.03528198,	0.03529328,	0.03530108,	0.03530644,	0.03531011,	0.03531261,	0.03531433,	0.03531550,	0.03531629,	0.03531684,	0.03531721,	0.03531746,	0.03531763},
            {0.01818271,	0.02109700,	0.02135776,	0.02124840,	0.02119991,	0.02121922,	0.02126643,	0.02131598,	0.02135864,	0.02139197,	0.02141656,	0.02143419,	0.02144664,	0.02145531,	0.02146131,	0.02146544,	0.02146827,	0.02147021,	0.02147153,	0.02147244,	0.02147305,	0.02147348,	0.02147376,	0.02147396,	0.02147409},
            {0.01004239,	0.01288759,	0.01306710,	0.01288662,	0.01278365,	0.01276358,	0.01278273,	0.01281295,	0.01284220,	0.01286629,	0.01288457,	0.01289790,	0.01290740,	0.01291406,	0.01291869,	0.01292189,	0.01292409,	0.01292559,	0.01292662,	0.01292733,	0.01292781,	0.01292814,	0.01292836,	0.01292851,	0.01292861},
            {0.00517127,	0.00795848,	0.00807411,	0.00783898,	0.00769463,	0.00764482,	0.00764287,	0.00765860,	0.00767779,	0.00769497,	0.00770853,	0.00771864,	0.00772595,	0.00773111,	0.00773472,	0.00773722,	0.00773894,	0.00774013,	0.00774094,	0.00774149,	0.00774187,	0.00774212,	0.00774230,	0.00774242,	0.00774250},
            {0.00232933,	0.00506989,	0.00513656,	0.00486034,	0.00468514,	0.00461330,	0.00459576,	0.00460079,	0.00461259,	0.00462468,	0.00463477,	0.00464252,	0.00464821,	0.00465227,	0.00465513,	0.00465712,	0.00465849,	0.00465944,	0.00466008,	0.00466053,	0.00466083,	0.00466104,	0.00466118,	0.00466127,	0.00466134},
            {0.00070923,	0.00341366,	0.00344375,	0.00313724,	0.00293950,	0.00285161,	0.00282275,	0.00282004,	0.00282648,	0.00283489,	0.00284248,	0.00284851,	0.00285304,	0.00285631,	0.00285862,	0.00286024,	0.00286136,	0.00286214,	0.00286267,	0.00286303,	0.00286328,	0.00286345,	0.00286356,	0.00286364,	0.00286370},
            {-0.00020506,	0.00247227,	0.00247562,	0.00214722,	0.00193328,	0.00183391,	0.00179696,	0.00178871,	0.00179134,	0.00179712,	0.00180293,	0.00180775,	0.00181144,	0.00181414,	0.00181607,	0.00181743,	0.00181837,	0.00181902,	0.00181947,	0.00181978,	0.00181998,	0.00182013,	0.00182023,	0.00182029,	0.00182034},
            {-0.00072691,	0.00193064,	0.00191481,	0.00157084,	0.00134541,	0.00123791,	0.00119525,	0.00118311,	0.00118304,	0.00118698,	0.00119152,	0.00119548,	0.00119859,	0.00120090,	0.00120256,	0.00120373,	0.00120454,	0.00120511,	0.00120550,	0.00120576,	0.00120595,	0.00120607,	0.00120616,	0.00120621,	0.00120625}
            };
        private static double[,] bc2TableL12P = {
            {50.02765819,	50.03203330,	50.03542368,	50.03798970,	50.03985184,	50.04117323,	50.04210995,	50.04275513,	50.04320350,	50.04351298,	50.04372450,	50.04386905,	50.04396795,	50.04403535,	50.04408137,	50.04411275,	50.04413415,	50.04414872,	50.04415866,	50.04416543,	50.04417004,	50.04417319,	50.04417533,	50.04417679,	50.04417778},
            {40.98343095,	40.98999341,	40.99476753,	40.99823052,	41.00067406,	41.00237636,	41.00356845,	41.00438283,	41.00494570,	41.00533276,	41.00559665,	41.00577669,	41.00589972,	41.00598351,	41.00604067,	41.00607965,	41.00610622,	41.00612431,	41.00613665,	41.00614505,	41.00615077,	41.00615468,	41.00615733,	41.00615914,	41.00616038},
            {33.30898077,	33.31742393,	33.32339971,	33.32764768,	33.33060300,	33.33264205,	33.33406060,	33.33502535,	33.33569014,	33.33614634,	33.33645692,	33.33666861,	33.33681319,	33.33691159,	33.33697872,	33.33702448,	33.33705566,	33.33707690,	33.33709137,	33.33710123,	33.33710795,	33.33711253,	33.33711565,	33.33711777,	33.33711922},
            {26.98044966,	26.99047559,	26.99747157,	27.00239056,	27.00578564,	27.00811517,	27.00972959,	27.01082466,	27.01157788,	27.01209414,	27.01244531,	27.01268453,	27.01284784,	27.01295897,	27.01303476,	27.01308642,	27.01312162,	27.01314559,	27.01316193,	27.01317306,	27.01318065,	27.01318581,	27.01318933,	27.01319173,	27.01319337},
            {21.74502188,	21.75641281,	21.76429586,	21.76980209,	21.77358395,	21.77616988,	21.77795765,	21.77916827,	21.78000002,	21.78056964,	21.78095691,	21.78122061,	21.78140060,	21.78152305,	21.78160656,	21.78166347,	21.78170224,	21.78172865,	21.78174665,	21.78175891,	21.78176726,	21.78177296,	21.78177683,	21.78177947,	21.78178127},
            {17.41039032,	17.42298770,	17.43166035,	17.43769228,	17.44182191,	17.44463913,	17.44658364,	17.44789892,	17.44880186,	17.44941991,	17.44983995,	17.45012590,	17.45032103,	17.45045378,	17.45054429,	17.45060598,	17.45064800,	17.45067663,	17.45069613,	17.45070942,	17.45071847,	17.45072464,	17.45072884,	17.45073171,	17.45073366},
            {13.82035613,	13.83404081,	13.84342886,	13.84993921,	13.85438641,	13.85741538,	13.85950366,	13.86091505,	13.86188344,	13.86254604,	13.86299624,	13.86330266,	13.86351174,	13.86365396,	13.86375093,	13.86381702,	13.86386204,	13.86389270,	13.86391360,	13.86392783,	13.86393753,	13.86394414,	13.86394864,	13.86395170,	13.86395379},
            {10.87057901,	10.88524696,	10.89528404,	10.90222964,	10.90696642,	10.91018881,	10.91240857,	10.91390795,	10.91493630,	10.91563972,	10.91611755,	10.91644276,	10.91666463,	10.91681554,	10.91691843,	10.91698855,	10.91703631,	10.91706884,	10.91709101,	10.91710612,	10.91711640,	10.91712341,	10.91712819,	10.91713144,	10.91713366},
            {8.45097463,	8.46653206,	8.47715683,	8.48449702,	8.48949660,	8.49289466,	8.49523393,	8.49681330,	8.49789618,	8.49863674,	8.49913973,	8.49948201,	8.49971552,	8.49987434,	8.49998262,	8.50005641,	8.50010668,	8.50014091,	8.50016424,	8.50018013,	8.50019096,	8.50019834,	8.50020336,	8.50020679,	8.50020912},
            {6.49048533,	6.50683206,	6.51797781,	6.52566766,	6.53090009,	6.53445381,	6.53689897,	6.53854923,	6.53968043,	6.54045390,	6.54097918,	6.54133661,	6.54158043,	6.54174626,	6.54185932,	6.54193636,	6.54198884,	6.54202459,	6.54204895,	6.54206554,	6.54207684,	6.54208454,	6.54208979,	6.54209337,	6.54209580},
            {4.91998791,	4.93701747,	4.94861265,	4.95660361,	4.96203636,	4.96572390,	4.96826003,	4.96997119,	4.97114388,	4.97194562,	4.97249004,	4.97286046,	4.97311314,	4.97328499,	4.97340215,	4.97348198,	4.97353636,	4.97357340,	4.97359864,	4.97361584,	4.97362755,	4.97363553,	4.97364097,	4.97364467,	4.97364720},
            {3.67844404,	3.69604591,	3.70801618,	3.71625772,	3.72185684,	3.72565536,	3.72826688,	3.73002847,	3.73123551,	3.73206064,	3.73262089,	3.73300207,	3.73326207,	3.73343890,	3.73355944,	3.73364159,	3.73369755,	3.73373565,	3.73376163,	3.73377931,	3.73379137,	3.73379958,	3.73380517,	3.73380898,	3.73381158},
            {2.71145297,	2.72951786,	2.74178990,	2.75023227,	2.75596434,	2.75985139,	2.76252298,	2.76432470,	2.76555907,	2.76640278,	2.76697562,	2.76736535,	2.76763117,	2.76781195,	2.76793519,	2.76801917,	2.76807638,	2.76811534,	2.76814189,	2.76815997,	2.76817229,	2.76818069,	2.76818641,	2.76819030,	2.76819296},
            {1.97080378,	1.98922959,	2.00173531,	2.01033244,	2.01616662,	2.02012149,	2.02283901,	2.02467139,	2.02592661,	2.02678451,	2.02736694,	2.02776318,	2.02803344,	2.02821723,	2.02834252,	2.02842790,	2.02848606,	2.02852567,	2.02855266,	2.02857105,	2.02858357,	2.02859211,	2.02859792,	2.02860188,	2.02860458},
            {1.41189878,	1.43059693,	1.44327765,	1.45199002,	1.45789993,	1.46190495,	1.46465636,	1.46651133,	1.46778190,	1.46865023,	1.46923973,	1.46964075,	1.46991427,	1.47010028,	1.47022708,	1.47031349,	1.47037234,	1.47041243,	1.47043974,	1.47045835,	1.47047103,	1.47047966,	1.47048555,	1.47048956,	1.47049229},
            {0.99627429,	1.01517192,	1.02797973,	1.03677527,	1.04273955,	1.04678047,	1.04955608,	1.05142715,	1.05270865,	1.05358440,	1.05417891,	1.05458333,	1.05485917,	1.05504675,	1.05517462,	1.05526175,	1.05532111,	1.05536153,	1.05538908,	1.05540784,	1.05542062,	1.05542933,	1.05543527,	1.05543931,	1.05544206},
            {0.69088768,	0.70992728,	0.72282466,	0.73167836,	0.73768047,	0.74174624,	0.74453856,	0.74642072,	0.74770974,	0.74859059,	0.74918855,	0.74959531,	0.74987273,	0.75006139,	0.75019000,	0.75027763,	0.75033733,	0.75037798,	0.75040569,	0.75042456,	0.75043741,	0.75044617,	0.75045214,	0.75045621,	0.75045898},
            {0.46922984,	0.48836745,	0.50132596,	0.51021900,	0.51624651,	0.52032889,	0.52313233,	0.52502186,	0.52631586,	0.52720008,	0.52780031,	0.52820862,	0.52848709,	0.52867646,	0.52880556,	0.52889352,	0.52895344,	0.52899425,	0.52902206,	0.52904100,	0.52905390,	0.52906270,	0.52906869,	0.52907277,	0.52907555},
            {0.31036669,	0.32957022,	0.34256932,	0.35148820,	0.35753227,	0.36162540,	0.36443601,	0.36633028,	0.36762747,	0.36851386,	0.36911555,	0.36952484,	0.36980399,	0.36999381,	0.37012321,	0.37021139,	0.37027145,	0.37031236,	0.37034023,	0.37035922,	0.37037216,	0.37038097,	0.37038697,	0.37039107,	0.37039385},
            {0.19786564,	0.21711284,	0.23013847,	0.23907407,	0.24512874,	0.24922873,	0.25204388,	0.25394113,	0.25524034,	0.25612808,	0.25673069,	0.25714060,	0.25742016,	0.25761027,	0.25773987,	0.25782818,	0.25788833,	0.25792930,	0.25795721,	0.25797623,	0.25798918,	0.25799801,	0.25800402,	0.25800812,	0.25801091},
            {0.11894583,	0.13822192,	0.15126489,	0.16021129,	0.16627276,	0.17037711,	0.17319514,	0.17509428,	0.17639475,	0.17728335,	0.17788653,	0.17829683,	0.17857666,	0.17876695,	0.17889666,	0.17898506,	0.17904526,	0.17908627,	0.17911421,	0.17913324,	0.17914621,	0.17915505,	0.17916107,	0.17916517,	0.17916796},
            {0.06394427,	0.08323964,	0.09629407,	0.10524755,	0.11131344,	0.11542061,	0.11824049,	0.12014084,	0.12144213,	0.12233127,	0.12293482,	0.12334536,	0.12362536,	0.12381576,	0.12394556,	0.12403400,	0.12409424,	0.12413527,	0.12416323,	0.12418228,	0.12419525,	0.12420409,	0.12421012,	0.12421422,	0.12421702},
            {0.02575926,	0.04506771,	0.05812986,	0.06708808,	0.07315692,	0.07726596,	0.08008707,	0.08198822,	0.08329004,	0.08417955,	0.08478333,	0.08519404,	0.08547415,	0.08566463,	0.08579447,	0.08588295,	0.08594322,	0.08598427,	0.08601224,	0.08603129,	0.08604427,	0.08605311,	0.08605914,	0.08606324,	0.08606604},
            {-0.00070093,	0.01861657,	0.03168404,	0.04064552,	0.04671638,	0.05082671,	0.05364866,	0.05555035,	0.05685254,	0.05774229,	0.05834624,	0.05875706,	0.05903724,	0.05922777,	0.05935765,	0.05944615,	0.05950644,	0.05954749,	0.05957547,	0.05959453,	0.05960751,	0.05961636,	0.05962238,	0.05962649,	0.05962929},
            {-0.01902737,	0.00029651,	0.01336774,	0.02233152,	0.02840381,	0.03251504,	0.03533758,	0.03723966,	0.03854211,	0.03943203,	0.04003610,	0.04044700,	0.04072723,	0.04091780,	0.04104770,	0.04113622,	0.04119652,	0.04123758,	0.04126556,	0.04128462,	0.04129761,	0.04130646,	0.04131249,	0.04131659,	0.04131939}
            };
        private static double[,] bc2TableL12A = {
            {6.08795193,	6.08912227,	6.08998054,	6.09059824,	6.09102932,	6.09132666,	6.09153326,	6.09167357,	6.09177014,	6.09183635,	6.09188140,	6.09191208,	6.09193304,	6.09194729,	6.09195702,	6.09196365,	6.09196816,	6.09197124,	6.09197334,	6.09197476,	6.09197574,	6.09197640,	6.09197685,	6.09197716,	6.09197737},
            {4.79775851,	4.79873206,	4.79943354,	4.79993328,	4.80027984,	4.80051793,	4.80068291,	4.80079476,	4.80087166,	4.80092434,	4.80096016,	4.80098455,	4.80100120,	4.80101253,	4.80102026,	4.80102552,	4.80102911,	4.80103155,	4.80103322,	4.80103435,	4.80103512,	4.80103565,	4.80103601,	4.80103625,	4.80103642},
            {3.72441800,	3.72524916,	3.72583406,	3.72624482,	3.72652710,	3.72671989,	3.72685296,	3.72694294,	3.72700469,	3.72704694,	3.72707565,	3.72709519,	3.72710852,	3.72711759,	3.72712377,	3.72712798,	3.72713085,	3.72713281,	3.72713414,	3.72713505,	3.72713567,	3.72713609,	3.72713638,	3.72713657,	3.72713670},
            {2.86221460,	2.86294823,	2.86345038,	2.86379688,	2.86403227,	2.86419182,	2.86430138,	2.86437521,	2.86442576,	2.86446030,	2.86448374,	2.86449968,	2.86451055,	2.86451794,	2.86452298,	2.86452642,	2.86452875,	2.86453035,	2.86453143,	2.86453217,	2.86453268,	2.86453302,	2.86453325,	2.86453341,	2.86453352},
            {2.17248994,	2.17315787,	2.17360155,	2.17390165,	2.17410278,	2.17423787,	2.17433006,	2.17439192,	2.17443416,	2.17446295,	2.17448247,	2.17449573,	2.17450477,	2.17451092,	2.17451510,	2.17451796,	2.17451990,	2.17452122,	2.17452212,	2.17452274,	2.17452316,	2.17452344,	2.17452363,	2.17452377,	2.17452386},
            {1.62510550,	1.62572861,	1.62613012,	1.62639595,	1.62657146,	1.62668812,	1.62676717,	1.62681995,	1.62685585,	1.62688028,	1.62689681,	1.62690803,	1.62691567,	1.62692086,	1.62692440,	1.62692681,	1.62692845,	1.62692957,	1.62693033,	1.62693085,	1.62693120,	1.62693144,	1.62693160,	1.62693172,	1.62693179},
            {1.19492060,	1.19551087,	1.19588003,	1.19611907,	1.19627436,	1.19637640,	1.19644498,	1.19649051,	1.19652137,	1.19654230,	1.19655644,	1.19656603,	1.19657255,	1.19657698,	1.19657999,	1.19658205,	1.19658344,	1.19658440,	1.19658504,	1.19658548,	1.19658579,	1.19658599,	1.19658613,	1.19658623,	1.19658629},
            {0.86321102,	0.86377370,	0.86411550,	0.86433183,	0.86446995,	0.86455955,	0.86461923,	0.86465859,	0.86468515,	0.86470311,	0.86471521,	0.86472340,	0.86472897,	0.86473275,	0.86473532,	0.86473707,	0.86473826,	0.86473907,	0.86473963,	0.86474000,	0.86474026,	0.86474043,	0.86474055,	0.86474063,	0.86474069},
            {0.61081662,	0.61135198,	0.61166781,	0.61186292,	0.61198511,	0.61206325,	0.61211473,	0.61214842,	0.61217103,	0.61218625,	0.61219649,	0.61220341,	0.61220810,	0.61221128,	0.61221345,	0.61221492,	0.61221592,	0.61221661,	0.61221707,	0.61221739,	0.61221760,	0.61221775,	0.61221785,	0.61221792,	0.61221796},
            {0.42335080,	0.42385643,	0.42414578,	0.42431981,	0.42442643,	0.42449342,	0.42453698,	0.42456521,	0.42458402,	0.42459662,	0.42460507,	0.42461076,	0.42461461,	0.42461723,	0.42461900,	0.42462021,	0.42462103,	0.42462159,	0.42462197,	0.42462223,	0.42462240,	0.42462252,	0.42462261,	0.42462266,	0.42462270},
            {0.28725549,	0.28772824,	0.28799001,	0.28814270,	0.28823376,	0.28828973,	0.28832549,	0.28834836,	0.28836345,	0.28837350,	0.28838019,	0.28838469,	0.28838773,	0.28838978,	0.28839118,	0.28839213,	0.28839277,	0.28839321,	0.28839351,	0.28839371,	0.28839385,	0.28839395,	0.28839401,	0.28839405,	0.28839408},
            {0.19080927,	0.19124680,	0.19148038,	0.19161175,	0.19168748,	0.19173266,	0.19176084,	0.19177851,	0.19179001,	0.19179757,	0.19180258,	0.19180592,	0.19180818,	0.19180970,	0.19181072,	0.19181142,	0.19181190,	0.19181222,	0.19181244,	0.19181259,	0.19181269,	0.19181276,	0.19181281,	0.19181284,	0.19181286},
            {0.12415797,	0.12455971,	0.12476558,	0.12487639,	0.12493747,	0.12497242,	0.12499343,	0.12500620,	0.12501431,	0.12501956,	0.12502298,	0.12502524,	0.12502675,	0.12502777,	0.12502845,	0.12502892,	0.12502923,	0.12502945,	0.12502959,	0.12502969,	0.12502976,	0.12502980,	0.12502983,	0.12502986,	0.12502987},
            {0.07928415,	0.07965154,	0.07983149,	0.07992331,	0.07997099,	0.07999663,	0.08001112,	0.08001946,	0.08002451,	0.08002764,	0.08002963,	0.08003092,	0.08003176,	0.08003233,	0.08003270,	0.08003295,	0.08003313,	0.08003324,	0.08003332,	0.08003337,	0.08003341,	0.08003343,	0.08003345,	0.08003346,	0.08003347},
            {0.04973853,	0.05007470,	0.05023150,	0.05030654,	0.05034245,	0.05035993,	0.05036874,	0.05037322,	0.05037560,	0.05037692,	0.05037766,	0.05037810,	0.05037836,	0.05037853,	0.05037864,	0.05037871,	0.05037875,	0.05037878,	0.05037880,	0.05037882,	0.05037883,	0.05037883,	0.05037884,	0.05037884,	0.05037884},
            {0.03068832,	0.03099739,	0.03113436,	0.03119515,	0.03122110,	0.03123171,	0.03123575,	0.03123698,	0.03123713,	0.03123691,	0.03123661,	0.03123634,	0.03123612,	0.03123595,	0.03123584,	0.03123575,	0.03123569,	0.03123565,	0.03123562,	0.03123561,	0.03123559,	0.03123558,	0.03123558,	0.03123557,	0.03123557},
            {0.01867285,	0.01895924,	0.01907982,	0.01912888,	0.01914669,	0.01915169,	0.01915184,	0.01915042,	0.01914876,	0.01914729,	0.01914614,	0.01914529,	0.01914468,	0.01914425,	0.01914395,	0.01914374,	0.01914359,	0.01914350,	0.01914343,	0.01914338,	0.01914335,	0.01914333,	0.01914331,	0.01914330,	0.01914330},
            {0.01130258,	0.01157069,	0.01167815,	0.01171789,	0.01172924,	0.01172981,	0.01172688,	0.01172338,	0.01172028,	0.01171783,	0.01171602,	0.01171471,	0.01171379,	0.01171314,	0.01171270,	0.01171239,	0.01171218,	0.01171204,	0.01171194,	0.01171187,	0.01171183,	0.01171180,	0.01171177,	0.01171176,	0.01171175},
            {0.00690356,	0.00715744,	0.00725476,	0.00728733,	0.00729372,	0.00729090,	0.00728561,	0.00728052,	0.00727633,	0.00727313,	0.00727080,	0.00726915,	0.00726799,	0.00726718,	0.00726663,	0.00726625,	0.00726599,	0.00726581,	0.00726568,	0.00726560,	0.00726554,	0.00726551,	0.00726548,	0.00726546,	0.00726545},
            {0.00432090,	0.00456405,	0.00465378,	0.00468100,	0.00468369,	0.00467834,	0.00467131,	0.00466503,	0.00466002,	0.00465626,	0.00465356,	0.00465165,	0.00465031,	0.00464939,	0.00464875,	0.00464832,	0.00464802,	0.00464781,	0.00464767,	0.00464758,	0.00464751,	0.00464747,	0.00464744,	0.00464742,	0.00464740},
            {0.00280149,	0.00303678,	0.00312095,	0.00314426,	0.00314426,	0.00313707,	0.00312876,	0.00312163,	0.00311603,	0.00311187,	0.00310889,	0.00310679,	0.00310532,	0.00310431,	0.00310362,	0.00310314,	0.00310281,	0.00310259,	0.00310244,	0.00310233,	0.00310226,	0.00310221,	0.00310218,	0.00310216,	0.00310214},
            {0.00188750,	0.00211711,	0.00219729,	0.00221779,	0.00221586,	0.00220735,	0.00219813,	0.00219038,	0.00218436,	0.00217991,	0.00217673,	0.00217450,	0.00217294,	0.00217187,	0.00217113,	0.00217062,	0.00217028,	0.00217004,	0.00216988,	0.00216977,	0.00216969,	0.00216964,	0.00216961,	0.00216958,	0.00216957},
            {0.00131544,	0.00154100,	0.00161833,	0.00163683,	0.00163354,	0.00162409,	0.00161423,	0.00160604,	0.00159971,	0.00159505,	0.00159174,	0.00158941,	0.00158779,	0.00158667,	0.00158590,	0.00158538,	0.00158502,	0.00158477,	0.00158460,	0.00158449,	0.00158441,	0.00158436,	0.00158432,	0.00158429,	0.00158428},
            {0.00093876,	0.00116146,	0.00123678,	0.00125387,	0.00124961,	0.00123949,	0.00122917,	0.00122067,	0.00121414,	0.00120934,	0.00120592,	0.00120353,	0.00120186,	0.00120071,	0.00119992,	0.00119938,	0.00119901,	0.00119876,	0.00119858,	0.00119847,	0.00119839,	0.00119833,	0.00119829,	0.00119827,	0.00119825},
            {0.00067706,	0.00089774,	0.00097164,	0.00098774,	0.00098279,	0.00097221,	0.00096157,	0.00095285,	0.00094616,	0.00094126,	0.00093778,	0.00093533,	0.00093364,	0.00093247,	0.00093166,	0.00093111,	0.00093073,	0.00093047,	0.00093030,	0.00093018,	0.00093010,	0.00093004,	0.00093000,	0.00092998,	0.00092996}
            };
        private static double[,] bc2TableL34P = {
            {48.64383223,	48.62804766,	48.61822917,	48.61204651,	48.60816099,	48.60568441,	48.60406102,	48.60300387,	48.60229758,	48.60182337,	48.60150541,	48.60129095,	48.60114555,	48.60104706,	48.60098011,	48.60093458,	48.60090360,	48.60088253,	48.60086817,	48.60085840,	48.60085174,	48.60084721,	48.60084412,	48.60084201,	48.60084058},
            {39.49053463,	39.48088601,	39.47495477,	39.47129856,	39.46905495,	39.46765649,	39.46675713,	39.46618030,	39.46579935,	39.46554574,	39.46537674,	39.46526324,	39.46518652,	39.46513467,	39.46509947,	39.46507555,	39.46505929,	39.46504823,	39.46504071,	39.46503558,	39.46503209,	39.46502971,	39.46502809,	39.46502699,	39.46502624},
            {31.72193277,	31.71771733,	31.71525790,	31.71387358,	31.71311419,	31.71269412,	31.71245363,	31.71231480,	31.71223091,	31.71217894,	31.71214618,	31.71212507,	31.71211122,	31.71210206,	31.71209594,	31.71209182,	31.71208904,	31.71208716,	31.71208588,	31.71208501,	31.71208442,	31.71208402,	31.71208375,	31.71208356,	31.71208344},
            {25.32618741,	25.32662664,	25.32715898,	25.32774159,	25.32827186,	25.32870419,	25.32903886,	25.32928289,	25.32945893,	25.32958351,	25.32967010,	25.32972995,	25.32977121,	25.32979947,	25.32981883,	25.32983207,	25.32984111,	25.32984727,	25.32985148,	25.32985434,	25.32985630,	25.32985763,	25.32985854,	25.32985916,	25.32985958},
            {20.05850895,	20.06293998,	20.06604780,	20.06832901,	20.06997575,	20.07114739,	20.07198158,	20.07255844,	20.07296060,	20.07323885,	20.07342934,	20.07355968,	20.07364894,	20.07370980,	20.07375136,	20.07377972,	20.07379905,	20.07381223,	20.07382121,	20.07382733,	20.07383150,	20.07383434,	20.07383628,	20.07383760,	20.07383850},
            {15.73369491,	15.74154266,	15.74685968,	15.75060072,	15.75320852,	15.75501732,	15.75628239,	15.75714653,	15.75774396,	15.75815493,	15.75843520,	15.75862646,	15.75875719,	15.75884623,	15.75890698,	15.75894841,	15.75897664,	15.75899588,	15.75900899,	15.75901792,	15.75902401,	15.75902815,	15.75903098,	15.75903290,	15.75903421},
            {12.19955574,	12.21031206,	12.21751094,	12.22249650,	12.22592419,	12.22827689,	12.22990994,	12.23101951,	12.23178380,	12.23230821,	12.23266521,	12.23290855,	12.23307474,	12.23318786,	12.23326502,	12.23331762,	12.23335346,	12.23337788,	12.23339452,	12.23340586,	12.23341358,	12.23341884,	12.23342243,	12.23342487,	12.23342653},
            {9.35032083,	9.36350932,	9.37228053,	9.37830556,	9.38241800,	9.38522494,	9.38716532,	9.38847987,	9.38938352,	9.39000268,	9.39042378,	9.39071062,	9.39090642,	9.39103966,	9.39113053,	9.39119246,	9.39123466,	9.39126340,	9.39128299,	9.39129633,	9.39130543,	9.39131162,	9.39131584,	9.39131872,	9.39132067},
            {7.06976170,	7.08495321,	7.09501639,	7.10189435,	7.10656813,	7.10974720,	7.11193927,	7.11342165,	7.11443937,	7.11513608,	7.11560964,	7.11593207,	7.11615211,	7.11630181,	7.11640389,	7.11647347,	7.11652086,	7.11655315,	7.11657515,	7.11659013,	7.11660035,	7.11660730,	7.11661204,	7.11661527,	7.11661747},
            {5.27533630,	5.29213160,	5.30322555,	5.31078228,	5.31590200,	5.31937637,	5.32176797,	5.32338333,	5.32449140,	5.32524952,	5.32576460,	5.32611521,	5.32635444,	5.32651717,	5.32662812,	5.32670374,	5.32675525,	5.32679034,	5.32681425,	5.32683053,	5.32684163,	5.32684919,	5.32685434,	5.32685785,	5.32686024},
            {3.88426517,	3.90230946,	3.91420222,	3.92228311,	3.92774632,	3.93144773,	3.93399255,	3.93570993,	3.93688728,	3.93769246,	3.93823937,	3.93861156,	3.93886548,	3.93903819,	3.93915594,	3.93923619,	3.93929085,	3.93932808,	3.93935345,	3.93937074,	3.93938251,	3.93939053,	3.93939600,	3.93939972,	3.93940226},
            {2.82203840,	2.84102800,	2.85352167,	2.86199508,	2.86771465,	2.87158509,	2.87424380,	2.87603692,	2.87726567,	2.87810574,	2.87867622,	2.87906440,	2.87932921,	2.87950931,	2.87963209,	2.87971577,	2.87977276,	2.87981158,	2.87983804,	2.87985606,	2.87986834,	2.87987670,	2.87988240,	2.87988628,	2.87988893},
            {2.02306027,	2.04274561,	2.05567832,	2.06443693,	2.07034199,	2.07433438,	2.07707507,	2.07892263,	2.08018827,	2.08105337,	2.08164077,	2.08204041,	2.08231302,	2.08249841,	2.08262480,	2.08271093,	2.08276960,	2.08280956,	2.08283679,	2.08285534,	2.08286798,	2.08287659,	2.08288245,	2.08288645,	2.08288917},
            {1.43126476,	1.45144853,	1.46469316,	1.47365305,	1.47968838,	1.48376609,	1.48656400,	1.48844948,	1.48974079,	1.49062329,	1.49122243,	1.49163003,	1.49190805,	1.49209712,	1.49222602,	1.49231385,	1.49237368,	1.49241443,	1.49244220,	1.49246111,	1.49247400,	1.49248278,	1.49248876,	1.49249283,	1.49249561},
            {0.99832541,	1.01885874,	1.03232008,	1.04141877,	1.04754342,	1.05167938,	1.05451623,	1.05642746,	1.05773617,	1.05863046,	1.05923754,	1.05965053,	1.05993221,	1.06012377,	1.06025435,	1.06034334,	1.06040395,	1.06044523,	1.06047337,	1.06049253,	1.06050558,	1.06051448,	1.06052054,	1.06052467,	1.06052748},
            {0.68531965,	0.70609375,	0.71970281,	0.72889534,	0.73507997,	0.73925486,	0.74211764,	0.74404597,	0.74536623,	0.74626832,	0.74688066,	0.74729721,	0.74758131,	0.74777451,	0.74790621,	0.74799596,	0.74805709,	0.74809872,	0.74812709,	0.74814642,	0.74815958,	0.74816855,	0.74817467,	0.74817883,	0.74818167},
            {0.46106486,	0.48200221,	0.49571032,	0.50496516,	0.51118933,	0.51538973,	0.51826943,	0.52020889,	0.52153663,	0.52244378,	0.52305953,	0.52347838,	0.52376404,	0.52395830,	0.52409073,	0.52418096,	0.52424243,	0.52428429,	0.52431282,	0.52433225,	0.52434549,	0.52435451,	0.52436065,	0.52436484,	0.52436769},
            {0.30178902,	0.32283528,	0.33660860,	0.34590403,	0.35215372,	0.35637048,	0.35926097,	0.36120749,	0.36253998,	0.36345033,	0.36406823,	0.36448853,	0.36477518,	0.36497011,	0.36510299,	0.36519354,	0.36525521,	0.36529722,	0.36532584,	0.36534534,	0.36535863,	0.36536768,	0.36537384,	0.36537804,	0.36538090},
            {0.18962077,	0.21073868,	0.22455432,	0.23387575,	0.24014162,	0.24436867,	0.24726590,	0.24921683,	0.25055226,	0.25146458,	0.25208381,	0.25250501,	0.25279227,	0.25298761,	0.25312077,	0.25321151,	0.25327332,	0.25331541,	0.25334410,	0.25336363,	0.25337695,	0.25338601,	0.25339219,	0.25339640,	0.25339927},
            {0.11125252,	0.13241728,	0.14626018,	0.15559815,	0.16187420,	0.16610766,	0.16900907,	0.17096271,	0.17229994,	0.17321348,	0.17383352,	0.17425527,	0.17454290,	0.17473849,	0.17487182,	0.17496268,	0.17502456,	0.17506671,	0.17509543,	0.17511499,	0.17512832,	0.17513740,	0.17514359,	0.17514780,	0.17515068},
            {0.05683809,	0.07803356,	0.09189410,	0.10124264,	0.10752512,	0.11176260,	0.11466661,	0.11662192,	0.11796028,	0.11887456,	0.11949510,	0.11991718,	0.12020504,	0.12040078,	0.12053422,	0.12062515,	0.12068708,	0.12072926,	0.12075800,	0.12077758,	0.12079092,	0.12080001,	0.12080620,	0.12081042,	0.12081329},
            {0.01921861,	0.04043442,	0.05430651,	0.06366190,	0.06994852,	0.07418856,	0.07709422,	0.07905059,	0.08038964,	0.08130439,	0.08192524,	0.08234754,	0.08263554,	0.08283138,	0.08296488,	0.08305585,	0.08311781,	0.08316001,	0.08318877,	0.08320836,	0.08322170,	0.08323080,	0.08323699,	0.08324121,	0.08324409},
            {-0.00672418,	0.01450529,	0.02838509,	0.03774502,	0.04403435,	0.04827607,	0.05118280,	0.05313986,	0.05447937,	0.05539442,	0.05601547,	0.05643790,	0.05672599,	0.05692190,	0.05705544,	0.05714644,	0.05720842,	0.05725063,	0.05727940,	0.05729899,	0.05731234,	0.05732144,	0.05732764,	0.05733186,	0.05733473},
            {-0.02459265,	-0.00335385,	0.01053118,	0.01989419,	0.02618536,	0.03042821,	0.03333566,	0.03529318,	0.03663299,	0.03754825,	0.03816943,	0.03859195,	0.03888011,	0.03907605,	0.03920962,	0.03930064,	0.03936263,	0.03940486,	0.03943363,	0.03945323,	0.03946658,	0.03947568,	0.03948187,	0.03948610,	0.03948897},
            {-0.03689601,	-0.01565074,	-0.00176207,	0.00760307,	0.01389552,	0.01813915,	0.02104711,	0.02300495,	0.02434497,	0.02526036,	0.02588165,	0.02630423,	0.02659242,	0.02678840,	0.02692199,	0.02701302,	0.02707502,	0.02711725,	0.02714603,	0.02716563,	0.02717898,	0.02718808,	0.02719428,	0.02719850,	0.02720138}
            };
        private static double[,] bc2TableL34A = {
            {5.34375651,	5.34661915,	5.34895587,	5.35074384,	5.35203977,	5.35295555,	5.35360203,	5.35404577,	5.35435335,	5.35456525,	5.35470989,	5.35480864,	5.35487616,	5.35492216,	5.35495355,	5.35497496,	5.35498955,	5.35499949,	5.35500627,	5.35501088,	5.35501403,	5.35501617,	5.35501763,	5.35501862,	5.35501930},
            {4.11149300,	4.11377309,	4.11565511,	4.11710429,	4.11815875,	4.11890571,	4.11943385,	4.11979675,	4.12004847,	4.12022197,	4.12034043,	4.12042133,	4.12047665,	4.12051434,	4.12054007,	4.12055761,	4.12056957,	4.12057771,	4.12058327,	4.12058705,	4.12058963,	4.12059138,	4.12059258,	4.12059339,	4.12059395},
            {3.10254876,	3.10438184,	3.10590891,	3.10709119,	3.10795436,	3.10856714,	3.10900102,	3.10929942,	3.10950654,	3.10964935,	3.10974689,	3.10981352,	3.10985908,	3.10989013,	3.10991132,	3.10992577,	3.10993562,	3.10994233,	3.10994691,	3.10995002,	3.10995215,	3.10995359,	3.10995458,	3.10995525,	3.10995571},
            {2.30865841,	2.31014766,	2.31139833,	2.31237142,	2.31308409,	2.31359105,	2.31395049,	2.31419791,	2.31436974,	2.31448827,	2.31456925,	2.31462457,	2.31466241,	2.31468820,	2.31470580,	2.31471780,	2.31472598,	2.31473156,	2.31473536,	2.31473795,	2.31473971,	2.31474091,	2.31474173,	2.31474229,	2.31474267},
            {1.68998750,	1.69120096,	1.69222868,	1.69303255,	1.69362328,	1.69404441,	1.69434342,	1.69454944,	1.69469261,	1.69479141,	1.69485893,	1.69490507,	1.69493663,	1.69495814,	1.69497282,	1.69498283,	1.69498966,	1.69499431,	1.69499748,	1.69499964,	1.69500111,	1.69500212,	1.69500280,	1.69500326,	1.69500358},
            {1.21463270,	1.21561488,	1.21645607,	1.21711853,	1.21760742,	1.21795690,	1.21820547,	1.21837695,	1.21849620,	1.21857854,	1.21863483,	1.21867330,	1.21869963,	1.21871757,	1.21872981,	1.21873817,	1.21874386,	1.21874774,	1.21875039,	1.21875219,	1.21875342,	1.21875425,	1.21875482,	1.21875521,	1.21875548},
            {0.85526655,	0.85604604,	0.85672543,	0.85726585,	0.85766711,	0.85795504,	0.85816033,	0.85830218,	0.85840094,	0.85846918,	0.85851585,	0.85854776,	0.85856959,	0.85858448,	0.85859464,	0.85860157,	0.85860630,	0.85860952,	0.85861171,	0.85861321,	0.85861423,	0.85861492,	0.85861540,	0.85861572,	0.85861594},
            {0.59031457,	0.59091161,	0.59144763,	0.59188077,	0.59220536,	0.59243958,	0.59260719,	0.59272327,	0.59280421,	0.59286020,	0.59289852,	0.59292472,	0.59294267,	0.59295490,	0.59296325,	0.59296895,	0.59297284,	0.59297548,	0.59297729,	0.59297852,	0.59297936,	0.59297993,	0.59298032,	0.59298058,	0.59298076},
            {0.39854788,	0.39897765,	0.39938455,	0.39972201,	0.39997858,	0.40016534,	0.40029970,	0.40039308,	0.40045835,	0.40050356,	0.40053453,	0.40055573,	0.40057025,	0.40058015,	0.40058691,	0.40059153,	0.40059468,	0.40059682,	0.40059828,	0.40059928,	0.40059996,	0.40060042,	0.40060073,	0.40060095,	0.40060109},
            {0.26357874,	0.26385623,	0.26414763,	0.26440032,	0.26459698,	0.26474207,	0.26484732,	0.26492086,	0.26497242,	0.26500822,	0.26503279,	0.26504962,	0.26506115,	0.26506902,	0.26507440,	0.26507807,	0.26508057,	0.26508228,	0.26508344,	0.26508423,	0.26508477,	0.26508514,	0.26508539,	0.26508556,	0.26508568},
            {0.17091845,	0.17105972,	0.17124943,	0.17142813,	0.17157278,	0.17168182,	0.17176193,	0.17181835,	0.17185812,	0.17188582,	0.17190487,	0.17191794,	0.17192691,	0.17193303,	0.17193722,	0.17194008,	0.17194202,	0.17194335,	0.17194426,	0.17194488,	0.17194530,	0.17194558,	0.17194578,	0.17194591,	0.17194600},
            {0.10883371,	0.10885623,	0.10895845,	0.10907399,	0.10917445,	0.10925295,	0.10931181,	0.10935378,	0.10938359,	0.10940446,	0.10941887,	0.10942877,	0.10943558,	0.10944023,	0.10944341,	0.10944558,	0.10944707,	0.10944808,	0.10944877,	0.10944924,	0.10944956,	0.10944977,	0.10944992,	0.10945002,	0.10945009},
            {0.06820659,	0.06812859,	0.06815759,	0.06822061,	0.06828448,	0.06833774,	0.06837908,	0.06840914,	0.06843076,	0.06844602,	0.06845660,	0.06846390,	0.06846893,	0.06847237,	0.06847473,	0.06847634,	0.06847744,	0.06847819,	0.06847870,	0.06847905,	0.06847928,	0.06847945,	0.06847956,	0.06847963,	0.06847968},
            {0.04223000,	0.04206957,	0.04203905,	0.04205961,	0.04209400,	0.04212698,	0.04215425,	0.04217477,	0.04218982,	0.04220058,	0.04220810,	0.04221332,	0.04221692,	0.04221939,	0.04222109,	0.04222225,	0.04222304,	0.04222358,	0.04222395,	0.04222420,	0.04222437,	0.04222449,	0.04222457,	0.04222462,	0.04222466},
            {0.02592771,	0.02570153,	0.02562390,	0.02561100,	0.02562222,	0.02563929,	0.02565554,	0.02566858,	0.02567850,	0.02568574,	0.02569086,	0.02569445,	0.02569694,	0.02569866,	0.02569984,	0.02570064,	0.02570120,	0.02570157,	0.02570183,	0.02570201,	0.02570213,	0.02570221,	0.02570226,	0.02570230,	0.02570233},
            {0.01586741,	0.01559012,	0.01547608,	0.01543742,	0.01543084,	0.01543571,	0.01544351,	0.01545084,	0.01545682,	0.01546137,	0.01546466,	0.01546700,	0.01546864,	0.01546978,	0.01547056,	0.01547110,	0.01547147,	0.01547172,	0.01547190,	0.01547201,	0.01547209,	0.01547215,	0.01547219,	0.01547221,	0.01547223},
            {0.00976369,	0.00944746,	0.00930582,	0.00924769,	0.00922768,	0.00922337,	0.00922481,	0.00922784,	0.00923087,	0.00923339,	0.00923530,	0.00923671,	0.00923771,	0.00923841,	0.00923890,	0.00923923,	0.00923947,	0.00923963,	0.00923973,	0.00923981,	0.00923986,	0.00923989,	0.00923992,	0.00923993,	0.00923994},
            {0.00614276,	0.00579741,	0.00563523,	0.00556265,	0.00553270,	0.00552158,	0.00551833,	0.00551817,	0.00551901,	0.00552004,	0.00552094,	0.00552165,	0.00552218,	0.00552256,	0.00552283,	0.00552302,	0.00552315,	0.00552324,	0.00552330,	0.00552334,	0.00552337,	0.00552339,	0.00552340,	0.00552341,	0.00552342},
            {0.00404372,	0.00367702,	0.00349982,	0.00341670,	0.00337950,	0.00336343,	0.00335676,	0.00335429,	0.00335355,	0.00335348,	0.00335365,	0.00335386,	0.00335404,	0.00335419,	0.00335430,	0.00335438,	0.00335444,	0.00335448,	0.00335450,	0.00335452,	0.00335453,	0.00335454,	0.00335455,	0.00335455,	0.00335456},
            {0.00284405,	0.00246195,	0.00227394,	0.00218326,	0.00214087,	0.00212126,	0.00211214,	0.00210801,	0.00210613,	0.00210529,	0.00210493,	0.00210478,	0.00210472,	0.00210470,	0.00210469,	0.00210470,	0.00210470,	0.00210470,	0.00210471,	0.00210471,	0.00210471,	0.00210471,	0.00210471,	0.00210471,	0.00210471},
            {0.00215638,	0.00176333,	0.00156766,	0.00147162,	0.00142555,	0.00140343,	0.00139258,	0.00138729,	0.00138461,	0.00138322,	0.00138248,	0.00138208,	0.00138184,	0.00138171,	0.00138162,	0.00138157,	0.00138154,	0.00138151,	0.00138150,	0.00138149,	0.00138148,	0.00138148,	0.00138147,	0.00138147,	0.00138147},
            {0.00175304,	0.00135228,	0.00115124,	0.00105143,	0.00100278,	0.00097891,	0.00096684,	0.00096073,	0.00095748,	0.00095571,	0.00095471,	0.00095413,	0.00095378,	0.00095356,	0.00095342,	0.00095332,	0.00095326,	0.00095322,	0.00095320,	0.00095318,	0.00095317,	0.00095316,	0.00095315,	0.00095315,	0.00095315},
            {0.00150640,	0.00110025,	0.00089545,	0.00079301,	0.00074257,	0.00071747,	0.00070456,	0.00069787,	0.00069424,	0.00069219,	0.00069101,	0.00069031,	0.00068987,	0.00068959,	0.00068941,	0.00068929,	0.00068921,	0.00068916,	0.00068913,	0.00068910,	0.00068909,	0.00068908,	0.00068907,	0.00068906,	0.00068906},
            {0.00134709,	0.00093719,	0.00072977,	0.00062551,	0.00057382,	0.00054786,	0.00053436,	0.00052728,	0.00052337,	0.00052114,	0.00051983,	0.00051904,	0.00051854,	0.00051823,	0.00051802,	0.00051788,	0.00051779,	0.00051773,	0.00051769,	0.00051766,	0.00051764,	0.00051763,	0.00051762,	0.00051762,	0.00051761},
            {0.00123790,	0.00082539,	0.00061615,	0.00051062,	0.00045806,	0.00043151,	0.00041760,	0.00041024,	0.00040614,	0.00040379,	0.00040239,	0.00040154,	0.00040100,	0.00040065,	0.00040043,	0.00040028,	0.00040018,	0.00040011,	0.00040007,	0.00040004,	0.00040002,	0.00040000,	0.00039999,	0.00039999,	0.00039998}
            };

        // numOfHolesizes x numOfResCurves x numOfCols
        private BWCubicSpline[, ,] splines = null;
        # endregion
        # region tables with epsilon correction
        // holesize = 8-1/2", 25 x 25 table
        private static double[,] bc0TableH12P_epsilon = {   // with epsilon correction
            {102.2616914,102.2715889,102.2790443,102.2845414,102.288451,102.2911852,102.2931037,102.2944157,102.2953231,102.2959472,102.2963728,102.2966632,102.2968617,102.2969968,102.2970891,102.297152,102.2971948,102.297224,102.2972439,102.2972575,102.2972667,102.297273,102.2972773,102.2972802,102.2972822},
            {84.34650764,84.35812865,84.36665254,84.37282624,84.37716496,84.38017538,84.38227653,84.38370832,84.38469612,84.38537451,84.38583659,84.38615164,84.38636685,84.38651336,84.38661331,84.38668145,84.38672787,84.3867595,84.38678106,84.38679574,84.38680575,84.38681257,84.38681721,84.38682038,84.38682253},
            {69.19008958,69.20311758,69.21252014,69.21925299,69.22394762,69.2271877,69.22944099,69.23097268,69.23202764,69.23275134,69.2332439,69.23357956,69.23380876,69.23396476,69.23407116,69.23414369,69.23419311,69.23422677,69.23424971,69.23426534,69.23427599,69.23428324,69.23428819,69.23429155,69.23429385},
            {56.7313149,56.74546469,56.75557279,56.76275708,56.76774025,56.77116708,56.77354434,56.77515757,56.77626742,56.77702816,56.77754565,56.77789818,56.77813884,56.77830261,56.77841429,56.77849042,56.77854229,56.77857762,56.7786017,56.7786181,56.77862927,56.77863689,56.77864207,56.77864561,56.77864801},
            {46.44832433,46.46336839,46.47404188,46.48158935,46.48680535,46.49038322,46.49286091,46.49454028,46.49569467,46.4964855,46.49702326,46.49738949,46.49763946,46.49780954,46.49792553,46.49800459,46.49805844,46.49809513,46.49812013,46.49813716,46.49814876,46.49815667,46.49816205,46.49816572,46.49816822},
            {37.93868562,37.95443843,37.96556256,37.97340078,37.97880382,37.98250331,37.98506203,37.98679482,37.98798524,37.98880042,37.98935458,37.98973191,37.98998943,37.99016462,37.99028409,37.99036552,37.99042099,37.99045877,37.99048452,37.99050206,37.99051401,37.99052215,37.9905277,37.99053148,37.99053405},
            {30.87273529,30.88906465,30.90055915,30.90863836,30.91419745,30.91799893,30.92062586,30.92240374,30.92362462,30.92446042,30.92502848,30.92541523,30.92567914,30.92585869,30.92598111,30.92606455,30.92612139,30.9261601,30.92618649,30.92620446,30.9262167,30.92622505,30.92623073,30.9262346,30.92623724},
            {25.0248105,25.04163362,25.05345025,25.06174175,25.06743972,25.07133268,25.07402113,25.07583985,25.0770884,25.07794297,25.07852371,25.07891904,25.07918881,25.07937231,25.07949744,25.07958272,25.07964081,25.07968038,25.07970734,25.07972571,25.07973822,25.07974675,25.07975256,25.07975652,25.07975921},
            {20.16189556,20.17917385,20.19129251,20.19978586,20.20561735,20.209599,20.21234747,20.21420622,20.21548197,20.21635503,20.21694826,20.21735208,20.21762762,20.21781506,20.21794285,20.21802995,20.21808928,20.21812969,20.21815723,20.21817599,20.21818877,20.21819748,20.21820341,20.21820746,20.21821021},
            {16.13492917,16.1526504,16.16506692,16.17376161,16.17972749,16.18379901,16.18660858,16.18850822,16.18981182,16.19070385,16.19130993,16.19172247,16.19200395,16.19219542,16.19232596,16.19241493,16.19247554,16.19251682,16.19254495,16.19256411,16.19257717,16.19258607,16.19259213,16.19259625,16.19259907},
            {12.80774242,12.82590725,12.83862438,12.84752364,12.85362681,12.85779051,12.86066295,12.86260474,12.86393712,12.86484875,12.86546812,12.86588968,12.86617731,12.86637296,12.86650636,12.86659727,12.8666592,12.86670138,12.86673012,12.8667497,12.86676304,12.86677213,12.86677832,12.86678254,12.86678541},
            {10.06981896,10.08842884,10.10144821,10.11055371,10.11679561,10.12105263,10.12398881,10.12597339,10.12733498,10.12826653,10.1288994,10.12933014,10.12962402,10.12982392,10.12996021,10.1300531,10.13011637,10.13015947,10.13018883,10.13020884,10.13022247,10.13023175,10.13023808,10.13024239,10.13024533},
            {7.8317391,7.85078701,7.864103325,7.873411362,7.879789504,7.884138183,7.887136979,7.889163596,7.890553894,7.891505019,7.892151161,7.892590922,7.892890953,7.893095031,7.893234171,7.893328996,7.893393589,7.893437584,7.893467565,7.893487987,7.893501901,7.893511381,7.89351784,7.89352224,7.893525238},
            {6.020877307,6.040341997,6.053939593,6.063438979,6.069945637,6.074380695,6.07743846,6.07950465,6.080921965,6.081891511,6.082550138,6.082998383,6.083304197,6.083512205,6.083654023,6.083750673,6.083816508,6.083861349,6.083891907,6.083912721,6.083926904,6.083936566,6.083943149,6.083947633,6.083950689},
            {4.571293421,4.591139269,4.604992491,4.614665067,4.621287729,4.625800616,4.628911447,4.63101322,4.632454813,4.633440906,4.634110746,4.634566609,4.634877614,4.63508915,4.635233373,4.63533166,4.635398611,4.635444211,4.635475287,4.635496454,4.635510877,4.635520702,4.635527396,4.635531957,4.635535064},
            {3.426802599,3.446981993,3.461057221,3.470879435,3.47760197,3.482181699,3.485338029,3.487470275,3.488932644,3.48993289,3.490612316,3.491074691,3.491390132,3.491604683,3.49175096,3.491850647,3.491918551,3.4919648,3.491996318,3.492017786,3.492032414,3.492042379,3.492049168,3.492053794,3.492056945},
            {2.535829733,2.556288449,2.570548,2.5804937,2.587298301,2.59193279,2.595126318,2.597283441,2.598762754,2.599774535,2.60046177,2.600929447,2.601248501,2.601465506,2.601613455,2.601714281,2.60178296,2.601829738,2.601861616,2.601883328,2.601898123,2.601908202,2.601915069,2.601919748,2.601922935},
            {1.852675121,1.873357921,1.887763948,1.897807106,1.904676155,1.909353499,1.912576066,1.914752577,1.91624508,1.917265833,1.917959139,1.918430937,1.918752796,1.918971708,1.919120956,1.919222666,1.919291947,1.919339135,1.919371292,1.919393195,1.91940812,1.919418287,1.919425214,1.919429934,1.919433149},
            {1.336645012,1.357501146,1.372019333,1.382136558,1.389054318,1.393763925,1.397008294,1.399199332,1.400701705,1.401729164,1.402427006,1.402901881,1.403225836,1.40344617,1.403596387,1.403698757,1.403768488,1.403815981,1.403848347,1.403870392,1.403885414,1.403895647,1.403902619,1.403907369,1.403910605},
            {0.951600866,0.97258726,0.987188809,0.997360624,1.004314061,1.009047194,1.012307408,1.014508981,1.0160185,1.01705081,1.017751929,1.018229027,1.018554494,1.018775856,1.018926772,1.019029619,1.019099674,1.019147388,1.019179905,1.019202052,1.019217143,1.019227424,1.019234428,1.0192392,1.019242451},
            {0.666600018,0.687681254,0.702342693,0.71255332,0.719531924,0.724281554,0.727552835,0.729761743,0.731276227,0.732311904,0.733015295,0.733493932,0.733820447,0.734042519,0.73419392,0.734297096,0.734367376,0.734415243,0.734447863,0.734470081,0.734485221,0.734495535,0.734502561,0.734507349,0.73451061},
            {0.457313631,0.478460782,0.4931631,0.503399836,0.510395179,0.515155691,0.518434225,0.520647921,0.522165636,0.523203497,0.523908361,0.524387996,0.524715189,0.524937721,0.525089434,0.525192823,0.525263248,0.525311214,0.525343901,0.525366165,0.525381336,0.525391671,0.525398712,0.525403509,0.525406778},
            {0.305411922,0.326602159,0.341330518,0.351583528,0.358589125,0.363356214,0.366639089,0.368855629,0.370375254,0.371414402,0.372120132,0.372600351,0.372927941,0.373150742,0.373302639,0.373406153,0.373476662,0.373524685,0.373557412,0.373579703,0.373594892,0.37360524,0.373612289,0.373617092,0.373620364},
            {0.196749126,0.217965599,0.232709208,0.242971423,0.249982652,0.254753268,0.258038431,0.260256449,0.261777057,0.262816864,0.263523033,0.264003549,0.26433134,0.264554277,0.264706266,0.264809842,0.264880395,0.264928447,0.264961194,0.264983498,0.264998696,0.26500905,0.265016104,0.26502091,0.265024184},
            {0.120063385,0.14129453,0.156046124,0.166312855,0.173326683,0.178098844,0.181384966,0.183603583,0.185124579,0.186164641,0.186870978,0.187351607,0.187679473,0.187902461,0.188054484,0.188158084,0.188228652,0.188276715,0.18830947,0.188331779,0.18834698,0.188357336,0.188364392,0.188369199,0.188372474}
            };
        private static double[,] bc0TableH12A_epsilon = {   // with epsilon correction
            {13.72599249,13.72734565,13.72825403,13.72886753,13.72927651,13.72954959,13.72973503,13.72985898,13.72994335,13.73000075,13.7300396,13.73006597,13.73008393,13.73009613,13.73010445,13.73011011,13.73011396,13.73011659,13.73011838,13.7301196,13.73012043,13.73012099,13.73012138,13.73012164,13.73012182},
            {11.0682732,11.06947441,11.07025512,11.07077037,11.07110819,11.07133112,11.07148124,11.071581,11.07164863,11.07169451,11.0717255,11.07174652,11.07176081,11.07177052,11.07177713,11.07178163,11.07178469,11.07178678,11.0717882,11.07178917,11.07178983,11.07179028,11.07179058,11.07179079,11.07179093},
            {8.834804724,8.835888723,8.836569206,8.8370066,8.837287729,8.837470559,8.837592388,8.837672734,8.837726918,8.837763544,8.837788221,8.83780492,8.83781627,8.837823968,8.837829208,8.837832774,8.837835202,8.837836854,8.837837979,8.837838746,8.837839268,8.837839624,8.837839866,8.837840031,8.837840144},
            {7.014803778,7.015802815,7.016408943,7.016787931,7.017026264,7.01717871,7.017279046,7.017344627,7.017388571,7.017418143,7.017438003,7.017451415,7.017460515,7.017466683,7.017470877,7.017473731,7.017475672,7.017476993,7.017477893,7.017478506,7.017478923,7.017479208,7.017479401,7.017479533,7.017479623},
            {5.530062491,5.530999464,5.531550076,5.531885016,5.532090897,5.532220229,5.532304182,5.532358492,5.532394614,5.532418793,5.532434971,5.532445867,5.532453248,5.532458244,5.532461638,5.532463946,5.532465516,5.532466584,5.532467311,5.532467806,5.532468144,5.532468373,5.53246853,5.532468636,5.532468709},
            {4.320754116,4.321648694,4.322159875,4.322463008,4.322645251,4.322757663,4.322829586,4.322875604,4.322905964,4.322926167,4.322939629,4.32294867,4.322954781,4.322958911,4.322961715,4.322963621,4.322964916,4.322965797,4.322966397,4.322966805,4.322967083,4.322967273,4.322967402,4.322967489,4.322967549},
            {3.337776087,3.338646319,3.339132427,3.339414531,3.339580838,3.339681717,3.339745387,3.339785692,3.339812072,3.339829524,3.339841104,3.339848858,3.339854088,3.339857618,3.339860012,3.339861638,3.339862743,3.339863494,3.339864005,3.339864353,3.33986459,3.339864751,3.339864861,3.339864936,3.339864987},
            {2.546631608,2.547492876,2.547965898,2.548235869,2.548392557,2.548486305,2.548544797,2.548581487,2.548605334,2.548621028,2.548631402,2.54863833,2.548642995,2.548646139,2.54864827,2.548649716,2.548650698,2.548651365,2.548651819,2.548652128,2.548652339,2.548652482,2.54865258,2.548652646,2.548652692},
            {1.911880627,1.912744345,1.913213037,1.913477319,1.913628935,1.913718706,1.913774221,1.913808792,1.913831138,1.913845782,1.913855433,1.913861864,1.913866188,1.913869099,1.91387107,1.913872407,1.913873314,1.913873931,1.913874351,1.913874637,1.913874831,1.913874964,1.913875054,1.913875115,1.913875157},
            {1.4094171,1.410290057,1.410759691,1.411022179,1.411171479,1.411259187,1.411313059,1.411346421,1.41136789,1.411381914,1.411391134,1.411397267,1.411401385,1.411404156,1.411406031,1.411407302,1.411408164,1.411408751,1.411409149,1.411409421,1.411409606,1.411409731,1.411409817,1.411409875,1.411409915},
            {1.016733163,1.017617613,1.018090149,1.018352372,1.018500465,1.018586892,1.018639671,1.018672199,1.018693053,1.018706636,1.018715547,1.018721465,1.018725434,1.018728103,1.018729908,1.018731131,1.018731961,1.018732525,1.018732909,1.01873317,1.018733347,1.018733468,1.018733551,1.018733607,1.018733645},
            {0.714599035,0.71549341,0.715968111,0.7162297,0.716376395,0.716461437,0.716513062,0.716544721,0.716564936,0.716578063,0.716586655,0.716592352,0.716596169,0.716598733,0.716600466,0.716601641,0.716602437,0.716602978,0.716603346,0.716603596,0.716603767,0.716603883,0.716603962,0.716604016,0.716604052},
            {0.486501014,0.487401001,0.487875248,0.488134545,0.48827878,0.488361745,0.488411754,0.488442236,0.488461606,0.488474137,0.488482315,0.488487727,0.488491348,0.488493777,0.488495418,0.48849653,0.488497283,0.488497795,0.488498143,0.48849838,0.488498541,0.488498651,0.488498725,0.488498776,0.488498811},
            {0.318215595,0.319115447,0.3195857,0.319840442,0.31998076,0.320060697,0.320108451,0.320137335,0.320155574,0.320167315,0.320174949,0.320179987,0.320183351,0.320185606,0.320187127,0.320188156,0.320188854,0.320189328,0.32018965,0.320189869,0.320190018,0.32019012,0.320190189,0.320190236,0.320190268},
            {0.196997951,0.197891823,0.19835454,0.198602497,0.19873748,0.198813471,0.198858362,0.198885245,0.198902082,0.198912849,0.198919816,0.198924397,0.198927448,0.198929488,0.198930864,0.198931793,0.198932423,0.19893285,0.198933141,0.198933338,0.198933473,0.198933564,0.198933627,0.198933669,0.198933698},
            {0.112079703,0.112962723,0.113415082,0.113654545,0.113783142,0.113854524,0.113896119,0.113920722,0.113935969,0.113945637,0.113951852,0.113955919,0.113958618,0.113960419,0.11396163,0.113962448,0.113963001,0.113963377,0.113963632,0.113963805,0.113963924,0.113964004,0.113964059,0.113964096,0.113964121},
            {0.054343386,0.055212276,0.055652561,0.055882593,0.056004281,0.056070752,0.056108867,0.056131076,0.056144661,0.056153184,0.056158616,0.056162148,0.056164481,0.056166033,0.056167074,0.056167776,0.056168251,0.056168572,0.056168791,0.056168939,0.05616904,0.056169109,0.056169155,0.056169187,0.056169209},
            {0.016403392,0.017256673,0.01768438,0.017904871,0.018019684,0.018081316,0.018116024,0.018135898,0.018147868,0.018155278,0.018159951,0.018162965,0.018164944,0.018166255,0.018167132,0.018167721,0.018168119,0.018168389,0.018168572,0.018168696,0.018168781,0.018168838,0.018168877,0.018168904,0.018168922},
            {-0.007637027,-0.006799247,-0.006383595,-0.006172076,-0.006063655,-0.006006492,-0.005974915,-0.00595718,-0.005946689,-0.005940296,-0.005936315,-0.005933773,-0.005932117,-0.005931026,-0.0059303,-0.005929812,-0.005929484,-0.005929262,-0.005929111,-0.005929009,-0.005928939,-0.005928892,-0.00592886,-0.005928838,-0.005928823},
            {-0.022261121,-0.021437734,-0.021033005,-0.020829504,-0.02072675,-0.020673527,-0.020644704,-0.020628845,-0.020619648,-0.020614144,-0.020610768,-0.02060864,-0.020607265,-0.020606367,-0.020605771,-0.020605373,-0.020605105,-0.020604924,-0.020604802,-0.020604719,-0.020604663,-0.020604625,-0.020604598,-0.020604581,-0.020604569},
            {-0.030573348,-0.029762795,-0.02936762,-0.029171058,-0.029073172,-0.02902332,-0.028996844,-0.028982583,-0.028974487,-0.028969738,-0.028966877,-0.028965098,-0.028963963,-0.028963228,-0.028962743,-0.02896242,-0.028962204,-0.028962059,-0.02896196,-0.028961894,-0.028961849,-0.028961818,-0.028961797,-0.028961783,-0.028961773},
            {-0.034616839,-0.03381734,-0.033430262,-0.03323952,-0.033145694,-0.033098641,-0.03307411,-0.033061169,-0.033053983,-0.033049857,-0.033047419,-0.03304593,-0.033044992,-0.033044391,-0.033043997,-0.033043737,-0.033043564,-0.033043447,-0.033043369,-0.033043315,-0.033043279,-0.033043255,-0.033043238,-0.033043227,-0.033043219},
            {-0.035834521,-0.035044168,-0.034663692,-0.034477654,-0.034387089,-0.034342278,-0.0343193,-0.034307412,-0.034300949,-0.034297319,-0.034295219,-0.034293959,-0.034293178,-0.034292683,-0.034292363,-0.034292152,-0.034292012,-0.034291919,-0.034291856,-0.034291813,-0.034291785,-0.034291765,-0.034291752,-0.034291743,-0.034291737},
            {-0.035315942,-0.034532843,-0.034157539,-0.033975156,-0.033887113,-0.033844027,-0.033822242,-0.033811162,-0.033805254,-0.033802004,-0.033800162,-0.033799078,-0.033798417,-0.033798003,-0.033797739,-0.033797566,-0.033797452,-0.033797376,-0.033797325,-0.033797291,-0.033797268,-0.033797252,-0.033797241,-0.033797234,-0.033797229},
            {-0.033849646,-0.033072106,-0.032700719,-0.032521085,-0.032434928,-0.03239313,-0.032372233,-0.032361753,-0.032356257,-0.032353288,-0.032351638,-0.032350684,-0.032350112,-0.032349759,-0.032349536,-0.032349391,-0.032349296,-0.032349233,-0.032349191,-0.032349163,-0.032349144,-0.032349131,-0.032349122,-0.032349116,-0.032349112}
            };
        private static double[,] bc0TableH34P_epsilon = {
            {101.2856137,101.2749579,101.268285,101.2641213,101.2615422,101.2599225,101.2588745,101.2581992,101.2577516,101.2574528,101.2572533,101.2571192,101.2570284,101.2569671,101.2569254,101.256897,101.2568778,101.2568647,101.2568557,101.2568497,101.2568455,101.2568427,101.2568408,101.2568395,101.2568386},
            {83.25501806,83.24969191,83.24637623,83.24437112,83.24317969,83.24246277,83.24201667,83.24173848,83.24155882,83.24144125,83.24136388,83.24131239,83.24127781,83.24125454,83.2412388,83.24122812,83.24122088,83.24121595,83.2412126,83.24121032,83.24120877,83.24120771,83.24120699,83.2412065,83.24120617},
            {67.97749081,67.97685536,67.97653787,67.97648296,67.97655629,67.97666762,67.97677633,67.97686549,67.97693426,67.97698496,67.97702112,67.97704654,67.97706427,67.97707649,67.97708491,67.97709069,67.97709464,67.97709734,67.97709919,67.97710045,67.9771013,67.97710189,67.97710229,67.97710256,67.97710274},
            {55.39540447,55.39876845,55.40103323,55.4026713,55.40384925,55.40468719,55.40528422,55.40569744,55.40598572,55.40618527,55.40632195,55.4064155,55.40647956,55.40652325,55.4065531,55.40657346,55.40658734,55.4065968,55.40660325,55.40660765,55.40661064,55.40661268,55.40661407,55.40661502,55.40661567},
            {44.99330445,45.00008988,45.00458018,45.00768596,45.0098259,45.01129874,45.01232351,45.01302107,45.01350219,45.01383263,45.01405774,45.01421124,45.01431611,45.01438751,45.01443621,45.01446942,45.01449205,45.01450747,45.01451798,45.01452513,45.01453001,45.01453333,45.0145356,45.01453714,45.01453819},
            {36.37707874,36.38682578,36.39325404,36.39764415,36.40062911,36.40266126,36.40406361,36.40501256,36.40566435,36.40611071,36.40641417,36.40662082,36.40676187,36.40685783,36.40692327,36.40696788,36.40699826,36.40701896,36.40703307,36.40704267,36.40704922,36.40705368,36.40705672,36.40705879,36.4070602},
            {29.22436717,29.2367111,29.24484658,29.25037265,29.25410739,29.256637,29.25837578,29.25954899,29.26035319,29.26090311,29.26127662,29.26153079,29.26170419,29.26182212,29.26190253,29.26195733,29.26199465,29.26202008,29.2620374,29.2620492,29.26205724,29.26206272,29.26206646,29.262069,29.26207073},
            {23.31855512,23.33319227,23.34284062,23.34937651,23.35377952,23.3567534,23.35879308,23.36016709,23.36110783,23.3617506,23.36218692,23.36248372,23.36268614,23.3628238,23.36291764,23.36298158,23.36302513,23.3630548,23.36307501,23.36308878,23.36309816,23.36310456,23.36310891,23.36311188,23.3631139},
            {18.43458405,18.45127264,18.46227709,18.46972008,18.47472448,18.47809876,18.48040992,18.48196523,18.48302933,18.48375602,18.48424912,18.48458447,18.48481314,18.48496863,18.48507461,18.48514683,18.48519602,18.48522952,18.48525235,18.4852679,18.48527849,18.48528571,18.48529063,18.48529398,18.48529626},
            {14.42965576,14.44817415,14.4603885,14.46864144,14.47418329,14.47791565,14.48046975,14.48218737,14.48336195,14.48416381,14.48470778,14.48507766,14.48532985,14.48550132,14.48561819,14.48569783,14.48575206,14.485789,14.48581417,14.48583132,14.485843,14.48585096,14.48585638,14.48586007,14.48586259},
            {11.16995301,11.19008848,11.20337037,11.21233753,11.21835322,11.22240128,11.22516955,11.22703028,11.22830227,11.22917041,11.22975924,11.23015958,11.23043251,11.23061807,11.23074454,11.23083071,11.2308894,11.23092937,11.23095661,11.23097516,11.2309878,11.23099641,11.23100228,11.23100627,11.231009},
            {8.542334683,8.563873872,8.578079353,8.587663202,8.594087517,8.598407608,8.601360354,8.603344304,8.604700143,8.605625324,8.606252762,8.606679301,8.606970084,8.607167766,8.607302498,8.607394296,8.607456816,8.607499394,8.607528409,8.60754817,8.607561635,8.607570808,8.607577057,8.607581315,8.607584215},
            {6.449655012,6.472382206,6.48736551,6.497467024,6.504233595,6.508781198,6.511888064,6.513974887,6.515400698,6.516373468,6.517033104,6.517481496,6.517787161,6.517994952,6.51813657,6.518233058,6.518298773,6.518343526,6.518374022,6.518394792,6.518408944,6.518418586,6.518425154,6.518429629,6.518432678},
            {4.807495857,4.831197506,4.846814775,4.857336342,4.864379766,4.869111005,4.87234208,4.874511724,4.875993829,4.877004864,4.877690382,4.878156336,4.878473959,4.878689872,4.878837023,4.878937279,4.879005559,4.879052058,4.879083745,4.879105325,4.87912003,4.879130048,4.879136872,4.879141522,4.879144689},
            {3.536716855,3.561192726,3.577309843,3.588160763,3.595420391,3.60029463,3.603622235,3.605856153,3.607381904,3.608422588,3.609128149,3.609607701,3.609934579,3.610156778,3.61030821,3.610411382,3.610481647,3.610529498,3.610562105,3.610584313,3.610599445,3.610609754,3.610616777,3.610621561,3.610624821},
            {2.568426648,2.593497442,2.609995231,2.621095305,2.628517688,2.633499195,2.636899028,2.639180955,2.640739265,2.641802048,2.642522541,2.643012217,2.643345986,2.643572864,2.643727482,2.643832823,2.643904565,2.643953422,2.643986714,2.644009389,2.644024839,2.644035364,2.644042534,2.644047419,2.644050748},
            {1.841034531,1.866548277,1.883326595,1.894608837,1.902149512,1.907208648,1.91066059,1.912977076,1.914558789,1.91563744,1.916368646,1.916865583,1.917204291,1.917434522,1.917591423,1.917698319,1.917771119,1.917820697,1.91785448,1.917877489,1.917893166,1.917903847,1.917911123,1.91791608,1.917919457},
            {1.302100159,1.327933881,1.344912473,1.356323566,1.363947321,1.369060691,1.3725489,1.374889375,1.376487302,1.377576931,1.378315543,1.378817496,1.379159615,1.379392161,1.379550638,1.379658606,1.379732137,1.379782211,1.379816333,1.379839573,1.379855407,1.379866195,1.379873544,1.37987855,1.379881961},
            {0.907757237,0.933816122,0.950933779,0.962433382,0.970113728,0.975263808,0.978776453,0.981133037,0.982741827,0.983838799,0.984582358,0.98508766,0.985432054,0.985666144,0.985825672,0.985934356,0.986008373,0.986058779,0.986093126,0.98611652,0.986132459,0.986143318,0.986150715,0.986155755,0.986159189},
            {0.62209452,0.648308532,0.665520553,0.677079463,0.684797345,0.689971589,0.693500227,0.69586731,0.697483159,0.698584893,0.699331657,0.699839125,0.70018499,0.700420078,0.700580285,0.70068943,0.700763762,0.700814382,0.700848875,0.700872367,0.700888374,0.700899279,0.700906708,0.700911769,0.700915218},
            {0.416517327,0.442835768,0.460110131,0.471707592,0.479449552,0.484639136,0.488177847,0.490551506,0.492171758,0.493276454,0.494025207,0.494534017,0.494880794,0.495116499,0.495277126,0.495386557,0.495461083,0.495511835,0.495546418,0.495569972,0.495586021,0.495596954,0.495604402,0.495609477,0.495612934},
            {0.269425945,0.295812102,0.313125831,0.32474706,0.332503566,0.337702267,0.34124689,0.343624372,0.345247167,0.346353565,0.347103456,0.347613033,0.34796033,0.348196387,0.348357252,0.348466846,0.348541482,0.34859231,0.348626944,0.348650533,0.348666605,0.348677555,0.348685014,0.348690096,0.348693558},
            {0.164994273,0.191421889,0.208758734,0.220393372,0.228157789,0.233361298,0.236908963,0.239288374,0.240912434,0.242019669,0.242770118,0.243280068,0.243627616,0.243863843,0.244024824,0.244134496,0.244209185,0.244260049,0.244294708,0.244318314,0.244334398,0.244345355,0.244352819,0.244357905,0.24436137},
            {0.09155519,0.118006204,0.135355171,0.146996299,0.154764247,0.159969742,0.163518579,0.165898692,0.167523191,0.168630708,0.169381338,0.169891408,0.170239036,0.170475316,0.170636333,0.170746029,0.170820735,0.17087161,0.170906276,0.170929887,0.170945974,0.170956934,0.1709644,0.170969487,0.170972953},
            {0.040374149,0.066836773,0.084190844,0.095834135,0.103602917,0.108808682,0.112357567,0.114737648,0.116362096,0.117469564,0.118220155,0.118730195,0.119077801,0.119314065,0.119475071,0.11958476,0.119659461,0.119710332,0.119744996,0.119768605,0.119784691,0.11979565,0.119803116,0.119808202,0.119811668}
            };
        private static double[,] bc0TableH34A_epsilon = {
            {12.82027429,12.82076724,12.82141311,12.82199782,12.82245709,12.82279603,12.82304145,12.82321254,12.82333231,12.82341536,12.82347228,12.82351125,12.82353795,12.82355616,12.8235686,12.82357708,12.82358287,12.82358681,12.8235895,12.82359133,12.82359258,12.82359343,12.82359401,12.82359441,12.82359468},
            {10.20249156,10.20260877,10.20293043,10.20326231,10.20353709,10.20374534,10.20389845,10.20400619,10.20408205,10.20413484,10.20417112,10.20419601,10.20421307,10.20422472,10.20423268,10.20423811,10.20424182,10.20424434,10.20424607,10.20424724,10.20424804,10.20424858,10.20424895,10.20424921,10.20424938},
            {8.0142763,8.01413073,8.01421327,8.014354046,8.014487445,8.014594752,8.014676183,8.014734556,8.014776129,8.014805277,8.014825402,8.014839248,8.014848764,8.014855268,8.014859718,8.014862757,8.01486483,8.014866244,8.014867208,8.014867865,8.014868313,8.014868618,8.014868826,8.014868967,8.014869064},
            {6.244130692,6.243802111,6.243709153,6.243706498,6.243732517,6.243762607,6.243788975,6.24380932,6.243824431,6.243835303,6.243842934,6.24384824,6.243851912,6.243854434,6.243856164,6.243857349,6.243858158,6.24385871,6.243859087,6.243859344,6.243859519,6.243859639,6.24385972,6.243859776,6.243859813},
            {4.814620855,4.814164034,4.813940887,4.81382943,4.813773061,4.813743519,4.81372719,4.813717972,4.813712479,4.813709104,4.813706987,4.813705628,4.813704737,4.813704149,4.813703756,4.813703492,4.813703313,4.813703193,4.813703111,4.813703055,4.813703018,4.813702992,4.813702974,4.813702962,4.813702954},
            {3.665778483,3.665231244,3.664910307,3.664715256,3.664594876,3.66451871,3.664468873,3.664436398,3.664414669,3.664400057,3.664390247,3.664383623,3.664379129,3.664376083,3.664374012,3.664372603,3.664371644,3.664370992,3.664370548,3.664370245,3.664370039,3.664369898,3.664369803,3.664369738,3.664369693},
            {2.748168523,2.747555613,2.747159184,2.74689829,2.746727005,2.746613564,2.746536851,2.746485684,2.74645089,2.746427227,2.746411217,2.74640035,2.746392949,2.746387922,2.746384497,2.746382164,2.746380576,2.746379494,2.746378757,2.746378255,2.746377913,2.74637768,2.746377522,2.746377414,2.74637734},
            {2.026162247,2.025498936,2.025042018,2.024727658,2.024514777,2.024370771,2.024271974,2.024205427,2.024159873,2.024128752,2.024107631,2.024093265,2.024083468,2.024076806,2.024072264,2.02406917,2.024067062,2.024065626,2.024064648,2.024063982,2.024063528,2.024063218,2.024063008,2.024062864,2.024062766},
            {1.4631613,1.462454087,1.46194482,1.461584263,1.461335459,1.461165061,1.461047196,1.46096737,1.460912526,1.460874966,1.460849432,1.460832045,1.460820178,1.460812104,1.460806599,1.460802847,1.46080029,1.460798549,1.460797363,1.460796554,1.460796004,1.460795628,1.460795373,1.460795199,1.46079508},
            {1.032834521,1.032083195,1.03152469,1.031121545,1.030839924,1.030645532,1.03051038,1.030418535,1.030355292,1.030311915,1.030282396,1.030262281,1.030248546,1.030239199,1.030232824,1.030228478,1.030225517,1.0302235,1.030222125,1.030221189,1.030220551,1.030220116,1.03021982,1.030219618,1.030219481},
            {0.710258392,0.709458368,0.70885039,0.708405809,0.708092743,0.707875551,0.707724052,0.707620878,0.707549733,0.70750089,0.707467629,0.707444955,0.707429469,0.707418927,0.707411736,0.707406834,0.707403494,0.707401219,0.707399668,0.707398611,0.707397891,0.707397401,0.707397067,0.707396839,0.707396684},
            {0.47370722,0.472852282,0.472193233,0.471707321,0.471363424,0.471124092,0.470956813,0.470842743,0.470764015,0.470709935,0.470673094,0.470647973,0.470630812,0.470619129,0.470611159,0.470605725,0.470602023,0.470599501,0.470597782,0.470596611,0.470595813,0.470595269,0.470594899,0.470594646,0.470594474},
            {0.304453904,0.303538691,0.302827353,0.302300386,0.301926351,0.301665577,0.301483101,0.301358575,0.301272588,0.301213503,0.301173244,0.301145788,0.30112703,0.301114259,0.301105546,0.301099606,0.301095558,0.3010928,0.301090921,0.301089641,0.301088768,0.301088174,0.301087769,0.301087493,0.301087305},
            {0.186656111,0.185677944,0.184914728,0.184348012,0.183945191,0.183664098,0.183467294,0.183332941,0.183240148,0.183176375,0.183132917,0.183103278,0.183083027,0.18306924,0.183059833,0.18305342,0.183049049,0.183046072,0.183044043,0.183042661,0.183041719,0.183041077,0.18304064,0.183040342,0.183040139},
            {0.106905798,0.10586533,0.10505266,0.104448769,0.104019318,0.103719553,0.103509638,0.103366317,0.103267323,0.103199285,0.103152919,0.103121296,0.10309969,0.103084979,0.103074942,0.103068099,0.103063436,0.10306026,0.103058095,0.10305662,0.103055615,0.10305493,0.103054464,0.103054146,0.103053929},
            {0.054562628,0.053463723,0.052605931,0.051968622,0.05151544,0.051199126,0.05097763,0.050826406,0.050721955,0.050650169,0.050601248,0.050567883,0.050545086,0.050529565,0.050518976,0.050511756,0.050506836,0.050503485,0.050501201,0.050499645,0.050498584,0.050497862,0.05049737,0.050497034,0.050496806},
            {0.021340826,0.020189676,0.019292379,0.018626152,0.018152578,0.017822107,0.017590732,0.017432779,0.017323688,0.017248716,0.017197626,0.017162782,0.017138975,0.017122767,0.017111708,0.017104169,0.017099031,0.017095532,0.017093146,0.017091521,0.017090414,0.017089659,0.017089146,0.017088795,0.017088557},
            {0.00108845,-0.000107436,-0.001038016,-0.001728381,-0.002218877,-0.002561054,-0.002800579,-0.002964073,-0.003076982,-0.003154573,-0.003207446,-0.003243505,-0.003268141,-0.003284914,-0.003296357,-0.003304159,-0.003309476,-0.003313097,-0.003315566,-0.003317247,-0.003318393,-0.003319174,-0.003319706,-0.003320068,-0.003320315},
            {-0.01065645,-0.011889231,-0.012846912,-0.013556782,-0.014060887,-0.014412451,-0.014658498,-0.014826421,-0.014942378,-0.01502206,-0.015076354,-0.015113382,-0.015138679,-0.015155902,-0.015167653,-0.015175664,-0.015181123,-0.015184842,-0.015187376,-0.015189103,-0.015190279,-0.015191081,-0.015191627,-0.015191999,-0.015192253},
            {-0.017006312,-0.018268659,-0.01924783,-0.019973072,-0.020487859,-0.020846772,-0.021097916,-0.021269297,-0.021387632,-0.021468943,-0.021524345,-0.021562128,-0.021587941,-0.021605515,-0.021617504,-0.021625679,-0.021631248,-0.021635043,-0.021637629,-0.021639391,-0.021640591,-0.021641409,-0.021641966,-0.021642346,-0.021642605},
            {-0.019986202,-0.021271812,-0.022267739,-0.023004897,-0.023527937,-0.023892513,-0.024147578,-0.024321616,-0.024441778,-0.02452434,-0.024580594,-0.024618956,-0.024645164,-0.024663006,-0.024675179,-0.024683479,-0.024689134,-0.024692986,-0.024695612,-0.024697401,-0.024698619,-0.02469945,-0.024700015,-0.024700401,-0.024700664},
            {-0.020854396,-0.022158051,-0.023166861,-0.02391313,-0.024442456,-0.024811337,-0.025069378,-0.025245432,-0.025366977,-0.025450487,-0.025507384,-0.025546184,-0.025572691,-0.025590738,-0.025603049,-0.025611443,-0.025617163,-0.025621059,-0.025623715,-0.025625524,-0.025626756,-0.025627596,-0.025628168,-0.025628558,-0.025628824},
            {-0.020430739,-0.021748154,-0.022766701,-0.023519818,-0.024053852,-0.024425948,-0.024686209,-0.024863763,-0.024986339,-0.025070553,-0.025127929,-0.025167055,-0.025193785,-0.025211982,-0.025224397,-0.025232861,-0.025238629,-0.025242558,-0.025245235,-0.02524706,-0.025248303,-0.025249149,-0.025249726,-0.02525012,-0.025250387},
            {-0.019283585,-0.020611289,-0.021637054,-0.022395218,-0.022932708,-0.023307159,-0.023569042,-0.023747692,-0.023871019,-0.023955747,-0.024013472,-0.024052836,-0.024079728,-0.024098036,-0.024110525,-0.024119041,-0.024124843,-0.024128796,-0.02413149,-0.024133325,-0.024134575,-0.024135427,-0.024136008,-0.024136403,-0.024136673},
            {-0.017797562,-0.019132831,-0.020163854,-0.020925674,-0.021465658,-0.021841803,-0.022104852,-0.022284288,-0.022408153,-0.02249325,-0.022551225,-0.022590759,-0.022617766,-0.022636153,-0.022648697,-0.022657249,-0.022663076,-0.022667046,-0.022669751,-0.022671594,-0.02267285,-0.022673706,-0.022674289,-0.022674686,-0.022674957}
            };
        private static double[,] bc0TableL12P_epsilon = {
            {50.07120754,50.07520744,50.07794931,50.0798481,50.0811434,50.08202467,50.08263174,50.08304179,50.08332302,50.08351538,50.08364606,50.08373499,50.08379566,50.08383693,50.08386506,50.08388424,50.0838973,50.0839062,50.08391226,50.08391639,50.0839192,50.08392112,50.08392243,50.08392332,50.08392392},
            {41.03009202,41.03425458,41.03710309,41.03907339,41.04041639,41.04132959,41.04195842,41.04238306,41.04267425,41.0428734,41.04300866,41.04310072,41.04316352,41.04320624,41.04323536,41.04325521,41.04326872,41.04327793,41.04328421,41.04328848,41.04329139,41.04329338,41.04329473,41.04329565,41.04329628},
            {33.35875916,33.36305863,33.36599718,33.36802801,33.36941145,33.37035177,33.37099909,33.37143614,33.37173578,33.37194071,33.37207989,33.3721746,33.37223921,33.37228316,33.37231312,33.37233354,33.37234745,33.37235692,33.37236338,33.37236777,33.37237077,33.37237281,33.3723742,33.37237515,33.3723758},
            {27.03285157,27.03726972,27.04028677,27.04237058,27.04378952,27.04475368,27.0454173,27.04586528,27.04617239,27.04638241,27.04652505,27.04662211,27.04668832,27.04673336,27.04676406,27.04678498,27.04679923,27.04680894,27.04681556,27.04682006,27.04682313,27.04682522,27.04682665,27.04682762,27.04682828},
            {21.79936945,21.80389866,21.80698965,21.80912362,21.81057627,21.81156315,21.8122423,21.81270072,21.81301498,21.81322987,21.81337581,21.81347511,21.81354286,21.81358893,21.81362035,21.81364175,21.81365634,21.81366627,21.81367304,21.81367765,21.81368079,21.81368293,21.81368438,21.81368538,21.81368605},
            {17.46623267,17.4708722,17.47403708,17.47622137,17.47770796,17.47871774,17.47941258,17.47988156,17.48020304,17.48042286,17.48057215,17.48067373,17.48074303,17.48079016,17.48082229,17.48084418,17.4808591,17.48086926,17.48087618,17.4808809,17.48088411,17.4808863,17.48088779,17.48088881,17.4808895},
            {13.87732245,13.88207463,13.88531523,13.88755126,13.8890728,13.8901062,13.89081724,13.89129712,13.89162606,13.89185098,13.89200373,13.89210766,13.89217856,13.89222679,13.89225966,13.89228206,13.89229732,13.89230772,13.8923148,13.89231963,13.89232291,13.89232515,13.89232668,13.89232772,13.89232843},
            {10.92826196,10.93312816,10.93644556,10.93873412,10.94029118,10.94134861,10.94207613,10.94256712,10.94290367,10.94313378,10.94329005,10.94339638,10.94346891,10.94351825,10.94355188,10.9435748,10.94359041,10.94360104,10.94360829,10.94361323,10.94361659,10.94361888,10.94362044,10.9436215,10.94362223},
            {8.508962298,8.51394156,8.517335155,8.51967585,8.521268187,8.522349474,8.523093363,8.52359538,8.523939471,8.524174738,8.524334508,8.524443221,8.524517379,8.524567816,8.524602201,8.524625634,8.524641595,8.524652466,8.524659875,8.524664921,8.524668359,8.524670701,8.524672297,8.524673384,8.524674125},
            {6.548360606,6.553447488,6.55691356,6.559303827,6.56092969,6.562033652,6.562793098,6.563305593,6.563656857,6.563897025,6.56406012,6.564171094,6.564246796,6.564298281,6.564333381,6.564357301,6.564373594,6.564384691,6.564392254,6.564397405,6.564400914,6.564403305,6.564404934,6.564406044,6.5644068},
            {4.977336537,4.98252135,4.986053283,4.988488555,4.990144836,4.991269363,4.992042913,4.992564906,4.992922672,4.993167279,4.993333388,4.993446412,4.993523511,4.993575947,4.993611695,4.993636057,4.99365265,4.993663952,4.993671654,4.9936769,4.993680475,4.99368291,4.993684569,4.993685699,4.993686469},
            {3.734887274,3.740157055,3.743746019,3.746220212,3.747902775,3.749045058,3.749830782,3.750360971,3.750724345,3.750972783,3.751141491,3.751256283,3.751334587,3.751387843,3.75142415,3.751448891,3.751465745,3.751477223,3.751485045,3.751490373,3.751494004,3.751496477,3.751498162,3.75149931,3.751500092},
            {2.766686477,2.772026514,2.775662523,2.778168768,2.77987295,2.781029827,2.781825552,2.782362471,2.782730449,2.782982032,2.783152873,2.783269116,2.783348409,2.783402337,2.783439103,2.783464157,2.783481223,2.783492846,2.783500767,2.783506162,2.783509839,2.783512343,2.783514049,2.783515212,2.783516004},
            {2.024634458,2.030029902,2.033702908,2.03623431,2.037955438,2.039123745,2.039927295,2.040469479,2.040841058,2.041095099,2.041267608,2.041384985,2.041465052,2.041519505,2.041556629,2.041581927,2.041599159,2.041610896,2.041618894,2.041624342,2.041628054,2.041630583,2.041632306,2.04163348,2.041634279},
            {1.464265601,1.469703013,1.473403953,1.475954308,1.477688182,1.478865076,1.479674503,1.480220638,1.480594918,1.480850802,1.481024562,1.481142789,1.481223436,1.481278283,1.481315676,1.481341157,1.481358514,1.481370335,1.481378391,1.481383879,1.481387617,1.481390165,1.4813919,1.481393082,1.481393888},
            {1.047203637,1.052671709,1.056392984,1.0589571,1.060700211,1.061883322,1.062696999,1.06324599,1.063622222,1.063879438,1.064054101,1.064172941,1.064254007,1.064309139,1.064346725,1.064372339,1.064389785,1.064401668,1.064409766,1.064415282,1.06441904,1.0644216,1.064423345,1.064424533,1.064425343},
            {0.740425981,0.745915666,0.749651214,0.752224959,0.753974522,0.755161967,0.755978603,0.756529582,0.756907171,0.757165314,0.757340604,0.757459872,0.757541228,0.757596558,0.757634279,0.757659985,0.757677494,0.757689419,0.757697546,0.757703082,0.757706853,0.757709423,0.757711173,0.757712366,0.757713179},
            {0.517460698,0.522965028,0.526710196,0.529290407,0.531044289,0.532234631,0.533053244,0.533605548,0.533984043,0.534242802,0.534418511,0.534538063,0.534619613,0.534675074,0.534712885,0.534738652,0.534756203,0.534768156,0.534776303,0.534781851,0.534785632,0.534788207,0.534789962,0.534791158,0.534791972},
            {0.357454115,0.362968015,0.36671943,0.369303821,0.371060486,0.37225269,0.373072571,0.373625725,0.374004799,0.374263954,0.37443993,0.374559664,0.374641338,0.374696884,0.374734752,0.374760558,0.374778135,0.374790107,0.374798266,0.374803822,0.374807609,0.374810188,0.374811946,0.374813143,0.374813959},
            {0.244039244,0.249559249,0.253314621,0.255901644,0.257660056,0.258853426,0.2596741,0.260227784,0.260607219,0.26086662,0.261042763,0.261162611,0.261244361,0.26129996,0.261337864,0.261363694,0.261381288,0.261393271,0.261401437,0.261406999,0.261410789,0.261413371,0.26141513,0.261416329,0.261417145},
            {0.16444808,0.169971949,0.173729807,0.176318476,0.178077975,0.179272068,0.180093232,0.180647244,0.181026903,0.181286455,0.181462702,0.181582619,0.181664417,0.181720048,0.181757974,0.181783819,0.181801423,0.181813413,0.181821584,0.181827149,0.181830942,0.181833525,0.181835285,0.181836484,0.181837301},
            {0.108989637,0.114515969,0.1182754,0.120865104,0.122625284,0.12381983,0.1246413,0.125195516,0.125575314,0.125834961,0.126011271,0.126131231,0.126213059,0.12626871,0.12630665,0.126332504,0.126350115,0.126362109,0.126370283,0.12637585,0.126379644,0.126382228,0.126383989,0.126385189,0.126386006},
            {0.070519351,0.076047279,0.079807723,0.082398091,0.084158707,0.08535354,0.086175205,0.086729551,0.087109437,0.087369144,0.087545494,0.087665482,0.087747329,0.087802992,0.087840941,0.087866801,0.087884416,0.087896413,0.087904589,0.087910157,0.087913952,0.087916537,0.087918298,0.087919497,0.087920315},
            {0.043904845,0.04943383,0.053194942,0.055785746,0.057546646,0.058741668,0.059563459,0.06011789,0.060497834,0.06075758,0.060933957,0.061053963,0.061135821,0.061191493,0.061229447,0.061255311,0.061272928,0.061284927,0.061293104,0.061298674,0.061302469,0.061305054,0.061306816,0.061308016,0.061308833},
            {0.025522859,0.031052559,0.034814121,0.037405218,0.039166311,0.040361458,0.041183335,0.041737823,0.042117805,0.042377577,0.042553972,0.042673989,0.042755856,0.042811534,0.042849491,0.042875358,0.042892977,0.042904977,0.042913155,0.042918725,0.04292252,0.042925106,0.042926868,0.042928068,0.042928885}
            };
        private static double[,] bc0TableL12A_epsilon = {
            {6.092313074,6.092533902,6.092677564,6.092773416,6.09283711,6.092879662,6.092908608,6.092927991,6.092941205,6.092950207,6.092956305,6.092960448,6.09296327,6.092965188,6.092966495,6.092967385,6.092967991,6.092968404,6.092968685,6.092968877,6.092969008,6.092969097,6.092969157,6.092969198,6.092969227},
            {4.800792371,4.800991158,4.801119228,4.801204067,4.801260151,4.801297483,4.801322813,4.801339743,4.801351272,4.801359119,4.801364432,4.801368039,4.801370496,4.801372166,4.801373303,4.801374078,4.801374606,4.801374965,4.80137521,4.801375376,4.80137549,4.801375567,4.80137562,4.801375656,4.80137568},
            {3.726192856,3.72637586,3.726492693,3.726569562,3.726620124,3.726653661,3.726676359,3.726691504,3.726701804,3.72670881,3.72671355,3.726716767,3.726718958,3.726720446,3.72672146,3.72672215,3.72672262,3.726722941,3.726723159,3.726723307,3.726723408,3.726723477,3.726723524,3.726723556,3.726723578},
            {2.862840904,2.863013898,2.8631235,2.863195195,2.863242153,2.863273203,2.863294173,2.863308144,2.863317636,2.863324086,2.863328449,2.863331408,2.863333424,2.863334792,2.863335725,2.86333636,2.863336792,2.863337086,2.863337287,2.863337423,2.863337516,2.86333758,2.863337623,2.863337652,2.863337673},
            {2.172117015,2.172284314,2.172389671,2.172458273,2.172503051,2.172532588,2.172552499,2.172565749,2.172574743,2.172580851,2.172584981,2.172587782,2.172589689,2.172590983,2.172591865,2.172592466,2.172592875,2.172593153,2.172593343,2.172593472,2.17259356,2.17259362,2.172593661,2.172593689,2.172593708},
            {1.623884928,1.624049314,1.624152352,1.6242192,1.624262715,1.624291361,1.624310646,1.624323465,1.624332161,1.624338065,1.624342054,1.624344759,1.624346601,1.624347851,1.624348703,1.624349283,1.624349677,1.624349946,1.624350129,1.624350254,1.624350339,1.624350397,1.624350436,1.624350463,1.624350481},
            {1.192971214,1.193134025,1.193235674,1.193301418,1.193344115,1.193372176,1.193391043,1.193403574,1.19341207,1.193417835,1.19342173,1.19342437,1.193426167,1.193427388,1.193428218,1.193428784,1.193429169,1.193429432,1.19342961,1.193429732,1.193429815,1.193429871,1.19342991,1.193429936,1.193429954},
            {0.860637658,0.860799054,0.86089944,0.860964177,0.861006125,0.861033648,0.861052132,0.861064398,0.86107271,0.861078347,0.861082155,0.861084736,0.861086492,0.861087685,0.861088497,0.861089049,0.861089426,0.861089682,0.861089857,0.861089976,0.861090057,0.861090112,0.861090149,0.861090175,0.861090192},
            {0.607713416,0.607872707,0.607971382,0.60803481,0.608075809,0.608102661,0.608120671,0.608132611,0.608140697,0.608146178,0.60814988,0.608152388,0.608154095,0.608155253,0.608156042,0.608156579,0.608156945,0.608157194,0.608157363,0.608157479,0.608157558,0.608157611,0.608157648,0.608157673,0.608157689},
            {0.41980846,0.419964521,0.420060744,0.420122365,0.420162082,0.420188039,0.420205422,0.420216934,0.420224723,0.420230002,0.420233564,0.420235978,0.42023762,0.420238734,0.420239493,0.42024001,0.420240361,0.420240601,0.420240764,0.420240875,0.420240951,0.420241002,0.420241037,0.420241061,0.420241078},
            {0.28336421,0.283515861,0.283608863,0.283668163,0.283706254,0.283731086,0.283747685,0.283758664,0.283766086,0.283771112,0.283774502,0.283776799,0.283778361,0.283779421,0.283780143,0.283780634,0.283780969,0.283781196,0.283781351,0.283781457,0.283781529,0.283781578,0.283781611,0.283781634,0.28378165},
            {0.186662314,0.186808633,0.186897823,0.18695441,0.186990619,0.187014154,0.187029853,0.187040221,0.187047222,0.18705196,0.187055154,0.187057317,0.187058788,0.187059786,0.187060465,0.187060927,0.187061242,0.187061456,0.187061602,0.187061702,0.187061769,0.187061816,0.187061847,0.187061868,0.187061883},
            {0.119851206,0.119991704,0.120076785,0.120130473,0.120164678,0.12018684,0.120201587,0.12021131,0.120217868,0.120222301,0.120225289,0.120227311,0.120228686,0.120229618,0.120230253,0.120230685,0.120230979,0.120231179,0.120231315,0.120231408,0.120231472,0.120231515,0.120231544,0.120231564,0.120231578},
            {0.074912916,0.075047584,0.075128583,0.075179406,0.07521164,0.075232453,0.075246267,0.075255358,0.075261482,0.075265618,0.075268403,0.075270288,0.075271569,0.075272437,0.075273028,0.075273431,0.075273704,0.075273891,0.075274018,0.075274104,0.075274163,0.075274203,0.075274231,0.075274249,0.075274262},
            {0.045389011,0.045518229,0.045595437,0.045643609,0.045674023,0.045693593,0.045706548,0.045715058,0.045720782,0.045724645,0.045727245,0.045729003,0.045730197,0.045731007,0.045731558,0.045731933,0.045732188,0.045732362,0.04573248,0.045732561,0.045732616,0.045732653,0.045732679,0.045732696,0.045732708},
            {0.026428627,0.026553026,0.026626895,0.02667274,0.026701559,0.02672004,0.026732244,0.026740246,0.026745621,0.026749245,0.026751683,0.026753331,0.02675445,0.026755208,0.026755724,0.026756076,0.026756315,0.026756477,0.026756588,0.026756664,0.026756715,0.02675675,0.026756774,0.02675679,0.026756801},
            {0.014557045,0.01467736,0.01474841,0.014792292,0.014819769,0.014837335,0.014848909,0.014856484,0.014861566,0.01486499,0.014867292,0.014868847,0.014869903,0.014870618,0.014871105,0.014871436,0.014871662,0.014871815,0.01487192,0.014871991,0.014872039,0.014872072,0.014872095,0.01487211,0.01487212},
            {0.007378753,0.007495742,0.007564502,0.007606794,0.007633185,0.007650011,0.007661074,0.007668305,0.007673151,0.007676413,0.007678605,0.007680085,0.00768109,0.00768177,0.007682234,0.007682549,0.007682763,0.007682909,0.007683008,0.007683076,0.007683122,0.007683154,0.007683175,0.00768319,0.007683199},
            {0.003210982,0.003325367,0.003392338,0.003433391,0.003458935,0.003475185,0.003485851,0.003492813,0.003497475,0.003500611,0.003502717,0.00350414,0.003505105,0.003505758,0.003506203,0.003506506,0.003506712,0.003506852,0.003506947,0.003507012,0.003507056,0.003507086,0.003507107,0.003507121,0.003507131},
            {8.83E-04,9.95E-04,0.00106059,0.001100708,0.001125614,0.00114143,0.001151798,0.001158558,0.001163082,0.001166123,0.001168165,0.001169544,0.001170479,0.001171112,0.001171543,0.001171836,0.001172036,0.001172172,0.001172264,0.001172327,0.00117237,0.001172399,0.001172419,0.001172432,0.001172442},
            {-3.78E-04,-2.67E-04,-2.02E-04,-1.63E-04,-1.38E-04,-1.23E-04,-1.12E-04,-1.06E-04,-1.01E-04,-9.85E-05,-9.65E-05,-9.51E-05,-9.42E-05,-9.36E-05,-9.32E-05,-9.29E-05,-9.27E-05,-9.26E-05,-9.25E-05,-9.24E-05,-9.24E-05,-9.23E-05,-9.23E-05,-9.23E-05,-9.23E-05},
            {-0.001041171,-9.31E-04,-8.67E-04,-8.28E-04,-8.04E-04,-7.89E-04,-7.79E-04,-7.73E-04,-7.68E-04,-7.65E-04,-7.63E-04,-7.62E-04,-7.61E-04,-7.60E-04,-7.60E-04,-7.60E-04,-7.60E-04,-7.59E-04,-7.59E-04,-7.59E-04,-7.59E-04,-7.59E-04,-7.59E-04,-7.59E-04,-7.59E-04},
            {-0.001379886,-0.001270711,-0.001207307,-0.001168723,-0.001144861,-0.001129756,-0.001119877,-0.001113447,-0.00110915,-0.001106263,-0.001104326,-0.00110302,-0.001102133,-0.001101533,-0.001101125,-0.001100847,-0.001100658,-0.001100529,-0.001100442,-0.001100382,-0.001100342,-0.001100314,-0.001100295,-0.001100282,-0.001100274},
            {-0.001543878,-0.00143523,-0.001372187,-0.001333852,-0.00131016,-0.00129517,-0.001285371,-0.001278995,-0.001274734,-0.001271872,-0.001269953,-0.001268657,-0.001267779,-0.001267184,-0.001266779,-0.001266504,-0.001266317,-0.00126619,-0.001266103,-0.001266044,-0.001266004,-0.001265976,-0.001265957,-0.001265945,-0.001265936},
            {-0.001614068,-0.001505792,-0.001443003,-0.001404843,-0.001381271,-0.001366361,-0.001356618,-0.00135028,-0.001346045,-0.001343201,-0.001341293,-0.001340006,-0.001339133,-0.001338542,-0.00133814,-0.001337867,-0.001337681,-0.001337554,-0.001337468,-0.001337409,-0.001337369,-0.001337342,-0.001337323,-0.001337311,-0.001337302}
            };
        private static double[,] bc0TableL34P_epsilon = {
            {48.64784659,48.64469514,48.64261167,48.64120639,48.64026566,48.63963402,48.63920288,48.63891351,48.63871592,48.63858116,48.63848981,48.63842773,48.63838541,48.63835665,48.63833705,48.63832369,48.6383146,48.63830841,48.63830419,48.63830131,48.63829935,48.63829802,48.63829711,48.63829649,48.63829607},
            {39.50455795,39.50218405,39.50061822,39.49956408,39.49885943,39.49838681,39.49806446,39.49784823,39.49770064,39.4976,39.4975318,39.49748545,39.49745387,39.4974324,39.49741777,39.4974078,39.49740101,39.49739639,39.49739324,39.49739109,39.49738963,39.49738863,39.49738796,39.49738749,39.49738718},
            {31.74587347,31.74419898,31.74309952,31.74236211,31.7418706,31.74154163,31.7413176,31.74116748,31.74106509,31.74099532,31.74094804,31.74091593,31.74089404,31.74087917,31.74086903,31.74086213,31.74085743,31.74085423,31.74085205,31.74085056,31.74084955,31.74084886,31.74084839,31.74084807,31.74084785},
            {25.35885016,25.35779023,25.35710112,25.35664266,25.356339,25.3561367,25.35599939,25.35590761,25.3558451,25.35580256,25.35577376,25.35575421,25.35574089,25.35573184,25.35572567,25.35572147,25.35571861,25.35571666,25.35571534,25.35571443,25.35571382,25.3557134,25.35571311,25.35571292,25.35571278},
            {20.09891561,20.0984,20.09807469,20.09786373,20.09772683,20.09763702,20.09757675,20.09753679,20.09750973,20.09749139,20.09747901,20.09747061,20.0974649,20.09746103,20.09745839,20.09745659,20.09745537,20.09745454,20.09745397,20.09745358,20.09745332,20.09745314,20.09745302,20.09745294,20.09745288},
            {15.7807778,15.78074444,15.78074165,15.7807502,15.78076124,15.78077125,15.78077936,15.78078539,15.7807898,15.78079294,15.78079513,15.78079665,15.7807977,15.78079842,15.78079891,15.78079925,15.78079948,15.78079964,15.78079975,15.78079982,15.78079987,15.7807999,15.78079993,15.78079994,15.78079995},
            {12.25211104,12.25250179,12.25278264,12.25298424,12.25312541,12.25322322,12.25329146,12.25333797,12.25337005,12.25339209,12.2534071,12.25341734,12.25342433,12.25342909,12.25343234,12.25343456,12.25343607,12.25343709,12.25343779,12.25343827,12.2534386,12.25343882,12.25343897,12.25343907,12.25343914},
            {9.407100931,9.407856297,9.408380867,9.408748314,9.409001231,9.40917444,9.409294321,9.409375565,9.409431414,9.409469676,9.409495696,9.409513418,9.409525514,9.409533745,9.409539358,9.409543184,9.409545791,9.409547566,9.409548776,9.4095496,9.409550162,9.409550544,9.409550805,9.409550982,9.409551103},
            {7.129597272,7.130659467,7.131388923,7.13189568,7.13224243,7.132478923,7.132642138,7.132752531,7.132828316,7.132880188,7.132915442,7.132939442,7.132955819,7.13296696,7.132974557,7.132979734,7.132983261,7.132985664,7.132987301,7.132988416,7.132989176,7.132989694,7.132990046,7.132990287,7.13299045},
            {5.337154556,5.338466149,5.339361879,5.339981571,5.340404331,5.340692061,5.340890347,5.341024328,5.341116241,5.341179124,5.341221845,5.341250923,5.341270763,5.341284258,5.341293459,5.34129973,5.341304002,5.341306911,5.341308894,5.341310244,5.341311164,5.341311791,5.341312219,5.341312509,5.341312708},
            {3.947157232,3.948664729,3.949690799,3.950398891,3.950881088,3.951208856,3.951434536,3.951586933,3.951691437,3.951762913,3.951811463,3.951844504,3.951867045,3.951882377,3.95189283,3.951899954,3.951904806,3.951908111,3.951910364,3.951911898,3.951912943,3.951913655,3.951914141,3.951914471,3.951914696},
            {2.885297129,2.886953304,2.888078039,2.888852927,2.889379979,2.889737936,2.889984259,2.890150528,2.890264512,2.890342458,2.890395396,2.89043142,2.890455995,2.890472709,2.890484104,2.89049187,2.89049716,2.890500762,2.890503218,2.89050489,2.89050603,2.890506806,2.890507335,2.890507695,2.890507941},
            {2.086186174,2.087951478,2.089148411,2.089972071,2.090531824,2.090911767,2.091173111,2.091349471,2.091470349,2.091552998,2.091609126,2.091647317,2.091673369,2.091691088,2.091703168,2.0917114,2.091717008,2.091720827,2.091723429,2.091725202,2.09172641,2.091727233,2.091727794,2.091728176,2.091728436},
            {1.49394883,1.495791716,1.497039791,1.497897911,1.498480728,1.498876157,1.499148073,1.499331529,1.499457254,1.499543209,1.499601578,1.499641292,1.499668383,1.499686807,1.499699368,1.499707928,1.499713759,1.49971773,1.499720436,1.499722279,1.499723535,1.499724391,1.499724974,1.499725371,1.499725641},
            {1.060419412,1.062316045,1.063599405,1.06448123,1.065079879,1.065485923,1.065765078,1.06595339,1.066082431,1.066170645,1.066230546,1.066271301,1.066299101,1.066318008,1.066330898,1.066339681,1.066345664,1.066349739,1.066352516,1.066354408,1.066355696,1.066356575,1.066357173,1.06635758,1.066357858},
            {0.746779746,0.748712794,0.75001995,0.750917707,0.75152697,0.751940119,0.752224114,0.75241567,0.752546923,0.752636646,0.752697568,0.752739018,0.752767292,0.75278652,0.752799629,0.752808562,0.752814646,0.752818791,0.752821615,0.752823538,0.752824849,0.752825742,0.75282635,0.752826765,0.752827047},
            {0.521892165,0.523849382,0.525172245,0.526080477,0.526696698,0.527114496,0.527401653,0.527595326,0.527728023,0.52781873,0.527880318,0.52792222,0.527950802,0.52797024,0.527983491,0.527992522,0.527998673,0.528002862,0.528005717,0.528007661,0.528008986,0.528009889,0.528010504,0.528010923,0.528011208},
            {0.362017784,0.363990665,0.365323641,0.366238584,0.366859248,0.367280006,0.367569174,0.367764192,0.367897804,0.367989134,0.368051145,0.368093334,0.368122111,0.368141681,0.368155023,0.368164115,0.368170308,0.368174526,0.3681774,0.368179358,0.368180692,0.368181601,0.36818222,0.368182642,0.368182929},
            {0.249327354,0.251310156,0.252649487,0.253568622,0.25419205,0.254614643,0.254905055,0.255100903,0.25523508,0.255326795,0.255389066,0.255431432,0.255460329,0.255479981,0.255493379,0.255502508,0.255508727,0.255512963,0.255515849,0.255517815,0.255519154,0.255520067,0.255520689,0.255521112,0.255521401},
            {0.170543937,0.172532925,0.173876183,0.17479789,0.175423005,0.175846715,0.176137881,0.176334232,0.176468751,0.176560698,0.176623126,0.176665598,0.176694568,0.17671427,0.176727701,0.176736854,0.176743088,0.176747334,0.176750228,0.176752198,0.176753541,0.176754456,0.176755079,0.176755504,0.176755793},
            {0.115826353,0.117819182,0.119164852,0.120088129,0.120714266,0.12113865,0.12143027,0.121626923,0.121761647,0.121853733,0.121916255,0.121958792,0.121987805,0.122007536,0.122020987,0.122030154,0.122036397,0.12204065,0.122043547,0.122045521,0.122046866,0.122047782,0.122048407,0.122048832,0.122049122},
            {0.078001931,0.079997153,0.081344312,0.082268549,0.082895309,0.083320101,0.083611995,0.08380883,0.083943677,0.084035847,0.084098425,0.084141,0.084170039,0.084189788,0.084203251,0.084212426,0.084218675,0.084222931,0.084225832,0.084227807,0.084229153,0.08423007,0.084230695,0.084231121,0.084231411},
            {0.051932069,0.053928798,0.055276886,0.056201716,0.056828858,0.0572539,0.057545961,0.057742906,0.057877829,0.057970049,0.058032662,0.05807526,0.058104315,0.058124074,0.058137545,0.058146724,0.058152977,0.058157235,0.058160137,0.058162114,0.058163461,0.058164378,0.058165004,0.058165429,0.05816572},
            {0.033995376,0.035993065,0.037341738,0.03826694,0.03889432,0.039319516,0.03961168,0.039808694,0.039943663,0.040035914,0.040098548,0.04014116,0.040170224,0.040189991,0.040203466,0.040212648,0.040218903,0.040223163,0.040226066,0.040228043,0.04022939,0.040230308,0.040230933,0.040231359,0.04023165},
            {0.021667738,0.023666042,0.025015088,0.025940525,0.026568053,0.026993346,0.027285575,0.027482631,0.027617628,0.027709898,0.027772545,0.027815166,0.027844237,0.027864007,0.027877485,0.027886669,0.027892925,0.027897186,0.027900089,0.027902067,0.027903414,0.027904332,0.027904958,0.027905384,0.027905674}
            };
        private static double[,] bc0TableL34A_epsilon = {
            {5.347727561,5.348243632,5.348610102,5.34886972,5.349049492,5.349173013,5.349258667,5.34931678,5.349356756,5.349384156,5.349402795,5.349415491,5.349424159,5.349430057,5.34943408,5.349436821,5.349438689,5.349439962,5.349440829,5.34944142,5.349441822,5.349442096,5.349442283,5.349442411,5.349442497},
            {4.114490881,4.114943482,4.11526449,4.115491737,4.115649023,4.115757063,4.115831968,4.115882782,4.115917734,4.115941689,4.115957984,4.115969083,4.115976661,4.115981817,4.115985333,4.11598773,4.115989363,4.115990475,4.115991234,4.11599175,4.115992102,4.115992341,4.115992505,4.115992616,4.115992692},
            {3.104420932,3.104821685,3.105105419,3.105306063,3.105444843,3.10554013,3.105606174,3.105650969,3.105681776,3.10570289,3.10571725,3.105727032,3.105733709,3.105738253,3.105741352,3.105743464,3.105744903,3.105745883,3.105746551,3.105747006,3.105747316,3.105747527,3.105747671,3.105747769,3.105747836},
            {2.309498947,2.309857605,2.310110998,2.310289955,2.310413633,2.310498505,2.31055731,2.310597186,2.310624607,2.310643396,2.310656175,2.31066488,2.310670822,2.310674865,2.310677622,2.310679501,2.310680782,2.310681654,2.310682248,2.310682653,2.310682929,2.310683117,2.310683245,2.310683332,2.310683391},
            {1.689918627,1.690241724,1.690469474,1.690630097,1.690741004,1.69081707,1.690869753,1.690905468,1.690930023,1.690946847,1.690958289,1.690966082,1.690971401,1.690975021,1.690977489,1.690979171,1.690980317,1.690981098,1.69098163,1.690981993,1.69098224,1.690982408,1.690982522,1.690982601,1.690982654},
            {1.213740352,1.214031885,1.21423693,1.214381342,1.214480969,1.214549259,1.214596539,1.214628584,1.214650612,1.214665703,1.214675965,1.214682954,1.214687724,1.21469097,1.214693184,1.214694693,1.21469572,1.214696421,1.214696898,1.214697223,1.214697444,1.214697595,1.214697698,1.214697768,1.214697816},
            {0.853626799,0.853888955,0.854072977,0.854202426,0.854291662,0.8543528,0.854395114,0.854423786,0.854443493,0.854456993,0.854466172,0.854472424,0.854476691,0.854479594,0.854481574,0.854482923,0.854483842,0.854484469,0.854484895,0.854485186,0.854485384,0.854485519,0.854485611,0.854485674,0.854485716},
            {0.588012549,0.588246704,0.58841082,0.588526161,0.588605626,0.588660048,0.588697705,0.588723218,0.588740752,0.588752761,0.588760927,0.588766488,0.588770284,0.588772867,0.588774628,0.588775828,0.588776646,0.588777203,0.588777582,0.588777841,0.588778017,0.588778137,0.588778219,0.588778275,0.588778312},
            {0.39567361,0.395880806,0.396025889,0.396127798,0.396197985,0.396246043,0.396279292,0.396301817,0.396317296,0.396327898,0.396335107,0.396340016,0.396343366,0.396345646,0.3963472,0.39634826,0.396348982,0.396349473,0.396349808,0.396350037,0.396350192,0.396350298,0.39635037,0.39635042,0.396350453},
            {0.26023375,0.260415441,0.260542629,0.260631958,0.260693478,0.260735603,0.260764747,0.26078449,0.260798058,0.260807351,0.260813669,0.260817972,0.260820909,0.260822907,0.26082427,0.260825198,0.260825831,0.260826262,0.260826556,0.260826756,0.260826892,0.260826985,0.260827048,0.260827091,0.260827121},
            {0.167212544,0.167370757,0.167481559,0.16755941,0.16761304,0.16764977,0.167675185,0.167692404,0.167704238,0.167712344,0.167717855,0.167721609,0.16772417,0.167725913,0.167727102,0.167727912,0.167728464,0.16772884,0.167729096,0.167729271,0.16772939,0.167729471,0.167729526,0.167729564,0.167729589},
            {0.104879201,0.10501652,0.105112804,0.105180512,0.105227184,0.105259162,0.105281295,0.105296294,0.105306603,0.105313666,0.105318468,0.105321738,0.105323971,0.10532549,0.105326525,0.105327231,0.105327712,0.10532804,0.105328263,0.105328415,0.105328519,0.10532859,0.105328638,0.10532867,0.105328693},
            {0.064110676,0.064230052,0.064313912,0.064372962,0.064413703,0.064441634,0.064460975,0.064474086,0.064483099,0.064489274,0.064493473,0.064496333,0.064498286,0.064499614,0.06450052,0.064501137,0.064501558,0.064501844,0.06450204,0.064502173,0.064502263,0.064502325,0.064502367,0.064502396,0.064502415},
            {0.038088394,0.038192902,0.038266496,0.038318406,0.038354262,0.038378863,0.038395908,0.038407465,0.038415413,0.038420859,0.038424563,0.038427086,0.038428808,0.03842998,0.038430779,0.038431324,0.038431695,0.038431948,0.03843212,0.038432238,0.038432317,0.038432372,0.038432409,0.038432434,0.038432452},
            {0.021818777,0.02191134,0.021976709,0.022022904,0.022054856,0.022076797,0.022092008,0.022102327,0.022109424,0.022114289,0.022117597,0.022119851,0.02212139,0.022122437,0.022123151,0.022123638,0.022123969,0.022124195,0.022124349,0.022124454,0.022124526,0.022124574,0.022124607,0.02212463,0.022124645},
            {0.011848591,0.011931818,0.011990769,0.012032513,0.012061425,0.012081298,0.012095083,0.012104438,0.012110874,0.012115286,0.012118288,0.012120333,0.012121729,0.012122679,0.012123327,0.012123769,0.01212407,0.012124275,0.012124414,0.01212451,0.012124574,0.012124619,0.012124649,0.012124669,0.012124683},
            {0.005875157,0.005951242,0.006005292,0.00604364,0.006070234,0.00608853,0.006101228,0.00610985,0.006115783,0.006119851,0.006122619,0.006124505,0.006125792,0.006126669,0.006127266,0.006127674,0.006127951,0.00612814,0.006128269,0.006128357,0.006128417,0.006128457,0.006128485,0.006128504,0.006128517},
            {0.002413722,0.00248445,0.002534828,0.002570634,0.002595496,0.002612613,0.0026245,0.002632573,0.00263813,0.002641941,0.002644535,0.002646301,0.002647508,0.002648329,0.002648889,0.002649271,0.002649531,0.002649708,0.002649829,0.002649911,0.002649967,0.002650005,0.002650031,0.002650049,0.002650061},
            {0.000493723,0.00056051,0.000608191,0.000642132,0.000665722,0.000681975,0.000693267,0.000700938,0.00070622,0.000709842,0.000712308,0.000713988,0.000715135,0.000715915,0.000716448,0.000716811,0.000717058,0.000717226,0.000717341,0.000717419,0.000717473,0.000717509,0.000717534,0.00071755,0.000717562},
            {-0.000518388,-0.000454447,-0.000408712,-0.000376115,-0.000353441,-0.000337811,-0.000326948,-0.000319566,-0.000314482,-0.000310995,-0.000308622,-0.000307005,-0.000305901,-0.000305149,-0.000304637,-0.000304287,-0.000304049,-0.000303887,-0.000303776,-0.000303701,-0.00030365,-0.000303615,-0.000303591,-0.000303575,-0.000303564},
            {-0.001020233,-0.000958317,-0.000913966,-0.000882325,-0.000860301,-0.000845113,-0.000834554,-0.000827378,-0.000822435,-0.000819045,-0.000816737,-0.000815164,-0.00081409,-0.000813359,-0.000812861,-0.000812521,-0.000812289,-0.000812132,-0.000812024,-0.000811951,-0.000811901,-0.000811867,-0.000811844,-0.000811828,-0.000811817},
            {-0.001246888,-0.001186399,-0.001143021,-0.001112053,-0.001090487,-0.00107561,-0.001065265,-0.001058233,-0.001053389,-0.001050066,-0.001047804,-0.001046263,-0.00104521,-0.001044494,-0.001044005,-0.001043672,-0.001043445,-0.001043291,-0.001043185,-0.001043113,-0.001043065,-0.001043031,-0.001043009,-0.001042993,-0.001042982},
            {-0.00133016,-0.001270669,-0.001227972,-0.001197473,-0.001176227,-0.001161567,-0.001151371,-0.00114444,-0.001139665,-0.00113639,-0.00113416,-0.00113264,-0.001131603,-0.001130896,-0.001130415,-0.001130086,-0.001129863,-0.00112971,-0.001129606,-0.001129536,-0.001129487,-0.001129454,-0.001129432,-0.001129417,-0.001129406},
            {-0.001341096,-0.001282299,-0.001240076,-0.001209904,-0.001188881,-0.001174372,-0.00116428,-0.001157419,-0.001152692,-0.00114945,-0.001147242,-0.001145738,-0.001144711,-0.001144011,-0.001143534,-0.001143209,-0.001142988,-0.001142837,-0.001142734,-0.001142664,-0.001142616,-0.001142584,-0.001142562,-0.001142547,-0.001142536},
            {-0.001316956,-0.001258642,-0.001216748,-0.001186803,-0.001165934,-0.00115153,-0.001141511,-0.001134698,-0.001130005,-0.001126785,-0.001124593,-0.001123099,-0.001122079,-0.001121385,-0.001120911,-0.001120589,-0.001120369,-0.001120219,-0.001120117,-0.001120047,-0.00112,-0.001119967,-0.001119945,-0.00111993,-0.00111992}
            };
        // holesize = 9-1/2", 25 x 25 table
        private static double[,] bc1TableH12P_epsilon = {
            {102.3226841,102.3114324,102.3039229,102.3003623,102.2991801,102.2990855,102.2993906,102.299777,102.3001288,102.3004109,102.3006219,102.3007745,102.3008829,102.3009585,102.301011,102.3010472,102.3010721,102.3010891,102.3011007,102.3011087,102.3011141,102.3011178,102.3011203,102.3011221,102.3011232},
            {84.38705885,84.3871629,84.38654917,84.38694827,84.38798244,84.38914701,84.3901966,84.39102803,84.39165771,84.39211696,84.39244235,84.39267007,84.39282836,84.39293739,84.39301237,84.39306376,84.3930989,84.3931229,84.39313929,84.39315046,84.39315808,84.39316327,84.39316681,84.39316923,84.39317087},
            {69.21114532,69.22041227,69.22572314,69.22972354,69.23288438,69.235318,69.23715155,69.23846919,69.23941168,69.24007509,69.24053459,69.24085145,69.24106957,69.24121883,69.24132102,69.24139085,69.24143851,69.24147102,69.24149319,69.2415083,69.2415186,69.24152562,69.24153041,69.24153366,69.24153588},
            {56.73334858,56.74977096,56.75991143,56.76695512,56.77197034,56.77554061,56.77809219,56.77986316,56.78110133,56.78195973,56.78254827,56.78295137,56.78322757,56.783416,56.78354473,56.78363258,56.78369248,56.7837333,56.78376114,56.7837801,56.78379302,56.78380183,56.78380783,56.78381192,56.7838147},
            {46.43274091,46.45472212,46.46873104,46.47827063,46.48483634,46.48937205,46.4925412,46.4947059,46.49620276,46.49723267,46.49793516,46.4984146,46.49874234,46.49896555,46.49911788,46.49922176,46.49929255,46.49934078,46.49937365,46.49939604,46.4994113,46.4994217,46.49942879,46.49943361,46.4994369},
            {37.9100134,37.93636558,37.95349757,37.96509318,37.97295734,37.97831243,37.98201131,37.98451653,37.98623847,37.98741828,37.98822067,37.9887672,37.98914029,37.98939416,37.9895673,37.98968531,37.98976571,37.98982048,37.9898578,37.98988323,37.98990055,37.98991235,37.98992039,37.98992587,37.9899296},
            {30.83441857,30.86429623,30.88400435,30.89732627,30.9062969,30.91235869,30.91651888,30.91932281,30.9212433,30.92255585,30.92344696,30.92405321,30.92446671,30.92474792,30.92493963,30.92507027,30.92515925,30.92521986,30.92526116,30.92528929,30.92530846,30.92532152,30.92533041,30.92533647,30.9253406},
            {24.97892668,25.01171518,25.03359138,25.04838974,25.05831985,25.06500149,25.06956996,25.07264011,25.07473846,25.07617037,25.07714147,25.07780164,25.0782517,25.07855766,25.07876619,25.07890827,25.07900503,25.07907093,25.07911584,25.07914642,25.07916726,25.07918146,25.07919113,25.07919772,25.07920221},
            {20.10941702,20.1447155,20.16848793,20.1845956,20.19538727,20.2026314,20.20757351,20.21088885,20.21315179,20.21469453,20.21574009,20.21645054,20.21693471,20.21726379,20.21748805,20.21764082,20.21774486,20.21781572,20.217864,20.21789688,20.21791928,20.21793455,20.21794494,20.21795203,20.21795686},
            {16.07629032,16.11383538,16.13931718,16.15661696,16.16820096,16.17596685,16.18125796,16.18480357,16.18722167,16.18886919,16.18998528,16.19074343,16.19126001,16.19161106,16.19185026,16.19201321,16.19212417,16.19219974,16.19225123,16.19228629,16.19231019,16.19232646,16.19233755,16.19234511,16.19235025},
            {12.74334661,12.78297135,12.81003427,12.82844237,12.84076779,12.84902486,12.85464615,12.85841043,12.86097631,12.86272383,12.86390733,12.86471111,12.86525871,12.8656308,12.86588432,12.86605702,12.86617462,12.8662547,12.86630927,12.86634643,12.86637175,12.866389,12.86640075,12.86640876,12.86641421},
            {10.00012552,10.04171388,10.07025791,10.08970439,10.10272632,10.11144628,10.1173796,10.12135099,10.12405706,10.12589957,10.12714716,10.12799435,10.12857146,10.12896358,10.12923074,10.12941272,10.12953664,10.12962102,10.12967852,10.12971768,10.12974436,10.12976254,10.12977492,10.12978335,10.1297891},
            {7.757218947,7.800665077,7.830592089,7.8510042,7.864673366,7.87382368,7.88004733,7.884211584,7.887048288,7.888979343,7.890286696,7.891174377,7.891779025,7.892189843,7.892469727,7.89266037,7.892790186,7.892878584,7.892938816,7.892979836,7.893007785,7.893026825,7.893039796,7.893048634,7.893054654},
            {5.94201806,5.9871955,6.018390505,6.039681498,6.053937731,6.063477729,6.06996405,6.074302713,6.077257521,6.07926862,6.080629994,6.081554273,6.082183812,6.082611523,6.082902908,6.08310138,6.083236527,6.083328552,6.083391256,6.08343396,6.083463056,6.083482877,6.083496381,6.08350558,6.083511848},
            {4.488613996,4.535365243,4.56769235,4.589760565,4.604533076,4.614414605,4.621130639,4.625621609,4.628679458,4.630760348,4.632168802,4.633124968,4.633776189,4.634218614,4.634520015,4.634725306,4.634865094,4.634960279,4.635025135,4.635069305,4.6350994,4.635119901,4.635133868,4.635143383,4.635149865},
            {3.340858593,3.388993966,3.422298251,3.445029874,3.460239903,3.470409482,3.477318626,3.481937349,3.485081495,3.487220775,3.488668589,3.4896514,3.490320733,3.490775445,3.49108521,3.491296194,3.491439856,3.491537679,3.491604333,3.491649726,3.491680654,3.491701723,3.491716077,3.491725855,3.491732518},
            {2.447187037,2.496497094,2.53061501,2.553892197,2.569458961,2.579862005,2.586927007,2.591648535,2.594861984,2.597048086,2.598527433,2.599531575,2.600215401,2.600679944,2.600996397,2.601211934,2.601358694,2.601458626,2.601526716,2.601573087,2.601604682,2.601626205,2.601640868,2.601650857,2.601657663},
            {1.761878059,1.812149047,1.846919897,1.870629077,1.886475586,1.897060424,1.904246176,1.909047062,1.91231387,1.91453596,1.916039512,1.917060015,1.917754951,1.918227025,1.918548602,1.918767625,1.918916758,1.919018305,1.919087495,1.919134615,1.91916672,1.91918859,1.91920349,1.919213641,1.919220556},
            {1.244180594,1.295212475,1.330490635,1.3545308,1.370589387,1.381310963,1.38858701,1.393446989,1.396753412,1.399002163,1.400523621,1.401556215,1.402259355,1.402736989,1.403062347,1.403283942,1.403434825,1.403537563,1.403607564,1.403655236,1.403687717,1.403709844,1.403724918,1.403735188,1.403742184},
            {0.857877514,0.909496752,0.945159104,0.969446232,0.985661226,0.996482746,1.003824349,1.00872702,1.012061962,1.014329859,1.015864152,1.016905403,1.017614411,1.01809602,1.01842408,1.018647513,1.018799646,1.018903234,1.018973814,1.019021881,1.019054631,1.019076941,1.01909214,1.019102494,1.019109548},
            {0.571950639,0.624012248,0.659957892,0.684423983,0.700750713,0.711642834,0.719030347,0.723962722,0.727317415,0.729598526,0.731141658,0.732188859,0.732901898,0.733386233,0.733716146,0.733940839,0.734093829,0.734198,0.734268977,0.734317314,0.734350248,0.734372683,0.734387967,0.73439838,0.734405474},
            {0.362008643,0.414392394,0.450539094,0.475129364,0.491532137,0.502471547,0.509889426,0.514841261,0.518208802,0.520498466,0.522047297,0.523098326,0.523813952,0.524300037,0.524631137,0.524856636,0.525010174,0.525114719,0.52518595,0.52523446,0.525267511,0.525290027,0.525305365,0.525315815,0.525322935},
            {0.209665508,0.262274017,0.298556508,0.323228126,0.339679346,0.350648172,0.358084571,0.363048093,0.36642326,0.368717957,0.370270122,0.37132338,0.372040508,0.372527606,0.372859393,0.373085359,0.373239214,0.373343974,0.373415351,0.373463961,0.37349708,0.373519642,0.373535012,0.373545484,0.373552618},
            {0.100721659,0.153480057,0.189849406,0.214570887,0.231050584,0.242036045,0.249482572,0.25445231,0.257831447,0.26012872,0.261682572,0.262736948,0.263454825,0.263942426,0.264274553,0.264500749,0.26465476,0.264759626,0.264831075,0.264879734,0.264912887,0.264935472,0.264950858,0.26496134,0.264968481},
            {0.023867485,0.076721611,0.113143404,0.137893131,0.15438787,0.165381506,0.172832673,0.177805083,0.181185837,0.183484115,0.185038602,0.186093388,0.186811536,0.187299315,0.187631562,0.187857839,0.188011904,0.188116807,0.188188282,0.188236958,0.188270122,0.188292715,0.188308106,0.188318591,0.188325735}
            };
        private static double[,] bc1TableH12A_epsilon = {
            {13.7301101,13.72826264,13.72812224,13.72854325,13.72903875,13.72945528,13.72977293,13.72999935,13.7301594,13.73027084,13.73034738,13.73039982,13.73043576,13.73046027,13.73047702,13.73048845,13.73049624,13.73050155,13.73050517,13.73050763,13.73050931,13.73051046,13.73051124,13.73051177,13.73051213},
            {11.0737041,11.07148982,11.07071526,11.07054313,11.07057715,11.0706593,11.07073907,11.07080202,11.07084886,11.07088244,11.0709059,11.07092214,11.07093335,11.07094103,11.07094629,11.07094989,11.07095235,11.07095402,11.07095517,11.07095594,11.07095648,11.07095684,11.07095708,11.07095725,11.07095737},
            {8.841068333,8.838763734,8.837611737,8.837040902,8.836748116,8.836586598,8.836489979,8.836430342,8.836391671,8.836366132,8.836349165,8.83633778,8.836330083,8.83632488,8.836321346,8.836318945,8.836317312,8.836316201,8.836315445,8.83631493,8.836314579,8.83631434,8.836314177,8.836314066,8.836313991},
            {7.021515595,7.019259311,7.017891577,7.017057376,7.016537358,7.016201968,7.015977558,7.015828267,7.015726675,7.015657465,7.015610553,7.015578662,7.015556919,7.015542136,7.015532059,7.015525192,7.015520515,7.01551733,7.015515159,7.015513681,7.015512674,7.015511987,7.01551152,7.015511201,7.015510984},
            {5.537395331,5.535251629,5.533765647,5.53275692,5.532078093,5.531618166,5.531300966,5.531086038,5.530938139,5.530836681,5.530767606,5.530720517,5.530688352,5.530666456,5.530651519,5.530641334,5.530634395,5.530629668,5.530626446,5.530624251,5.530622756,5.530621737,5.530621043,5.53062057,5.530620247},
            {4.328778461,4.3267875,4.325252185,4.324134303,4.323348165,4.322801367,4.322418358,4.322156425,4.321975167,4.321850387,4.321765244,4.321707118,4.321667376,4.321640305,4.321621829,4.321609229,4.321600643,4.321594792,4.321590804,4.321588088,4.321586236,4.321584975,4.321584116,4.32158353,4.321583131},
            {3.346253625,3.34443673,3.342897698,3.341716041,3.340859144,3.340252549,3.339823274,3.339527899,3.339322736,3.339181168,3.339084423,3.339018313,3.338973083,3.33894226,3.338921217,3.338906864,3.338897081,3.338890415,3.338885871,3.338882775,3.338880666,3.338879229,3.338878249,3.338877582,3.338877127},
            {2.55532035,2.553688599,2.552177243,2.550964492,2.550063691,2.549417404,2.54895647,2.548637833,2.548415879,2.548262447,2.548157473,2.548085683,2.548036544,2.548003045,2.54798017,2.547964565,2.547953928,2.547946679,2.547941738,2.547938371,2.547936077,2.547934514,2.547933449,2.547932723,2.547932229},
            {1.920589683,1.919147304,1.91768368,1.916461807,1.915535506,1.914863441,1.914381012,1.914046217,1.913812449,1.913650603,1.913539762,1.913463911,1.913411969,1.913376549,1.913352358,1.913335853,1.913324601,1.913316933,1.913311705,1.913308144,1.913305717,1.913304063,1.913302936,1.913302168,1.913301645},
            {1.418063676,1.416805871,1.415399451,1.414181215,1.413240793,1.412551797,1.412054433,1.411708108,1.411465783,1.411297788,1.411182636,1.41110379,1.411049775,1.411012933,1.410987767,1.410970594,1.410958886,1.410950907,1.410945467,1.41094176,1.410939234,1.410937513,1.410936341,1.410935542,1.410934997},
            {1.025308853,1.024221988,1.022872788,1.021662928,1.020713711,1.020012287,1.019503468,1.019148122,1.018899033,1.018726145,1.018607549,1.018526304,1.018470627,1.018432643,1.018406693,1.018388983,1.018376908,1.018368678,1.018363067,1.018359244,1.018356639,1.018354864,1.018353654,1.01835283,1.018352269},
            {0.723123057,0.722185006,0.720884965,0.719681666,0.718724133,0.718011354,0.717492141,0.717128634,0.71687343,0.716696123,0.716574417,0.716491006,0.716433829,0.716394814,0.716368155,0.716349961,0.716337555,0.716329099,0.716323334,0.716319406,0.716316729,0.716314905,0.716313662,0.716312815,0.716312238},
            {0.495003477,0.494185249,0.492920344,0.491717138,0.490748411,0.490022997,0.489492816,0.489120892,0.488859458,0.488677682,0.488552843,0.488467257,0.488408575,0.488368528,0.488341161,0.488322482,0.488309745,0.488301063,0.488295144,0.488291111,0.488288362,0.488286489,0.488285213,0.488284344,0.488283751},
            {0.326733896,0.326002649,0.324755743,0.323543813,0.322559353,0.321818885,0.321276373,0.320895248,0.320627109,0.320440565,0.320312405,0.32022452,0.320164254,0.32012312,0.320095009,0.320075821,0.320062736,0.320053818,0.320047736,0.320043593,0.320040769,0.320038845,0.320037534,0.320036641,0.320036032},
            {0.205571242,0.204894304,0.203648237,0.202418677,0.201413854,0.200655847,0.200099596,0.199708456,0.199433116,0.199241494,0.199109816,0.199019505,0.198957568,0.198915292,0.198886399,0.198866676,0.198853226,0.198844059,0.198837808,0.198833549,0.198830647,0.198828669,0.198827321,0.198826403,0.198825777},
            {0.120741729,0.120089994,0.118830105,0.117575699,0.116547016,0.115769743,0.115198865,0.114797245,0.114514448,0.114317601,0.114182317,0.114089527,0.114025887,0.113982446,0.113952757,0.11393249,0.11391867,0.11390925,0.113902826,0.11389845,0.113895467,0.113893435,0.11389205,0.113891106,0.113890464},
            {0.063117461,0.062467828,0.061183503,0.059899724,0.058845445,0.058048341,0.057462729,0.057050686,0.056760528,0.05655855,0.056419736,0.056324523,0.056259222,0.056214646,0.056184181,0.056163385,0.056149204,0.056139538,0.056132947,0.056128456,0.056125395,0.056123309,0.056121888,0.05612092,0.056120261},
            {0.025300211,0.024636701,0.023321965,0.022007282,0.020927591,0.020111337,0.019511715,0.01908985,0.018792796,0.018586027,0.018443927,0.018346463,0.018279618,0.018233989,0.018202805,0.018181519,0.018167002,0.018157108,0.018150361,0.018145765,0.018142632,0.018140497,0.018139042,0.018138051,0.018137376},
            {0.001381606,0.000695122,-0.000651777,-0.001996303,-0.003099629,-0.003933353,-0.004545616,-0.004976282,-0.005279489,-0.005490519,-0.005635538,-0.005735,-0.005803213,-0.005849773,-0.005881594,-0.005903316,-0.005918128,-0.005928224,-0.005935108,-0.005939799,-0.005942996,-0.005945174,-0.005946658,-0.00594767,-0.005948359},
            {-0.013129148,-0.013842555,-0.015220521,-0.016592254,-0.01771656,-0.018565573,-0.019188803,-0.019627065,-0.019935564,-0.020150252,-0.020297772,-0.020398944,-0.020468326,-0.020515685,-0.02054805,-0.020570143,-0.020585208,-0.020595477,-0.020602479,-0.020607249,-0.020610501,-0.020612716,-0.020614226,-0.020615254,-0.020615955},
            {-0.021339815,-0.022081004,-0.023487508,-0.024883186,-0.02602557,-0.026887599,-0.0275201,-0.027964753,-0.028277693,-0.028495442,-0.028645054,-0.028747655,-0.028818014,-0.028866038,-0.028898858,-0.02892126,-0.028936537,-0.028946949,-0.028954049,-0.028958887,-0.028962184,-0.02896443,-0.028965961,-0.028967004,-0.028967714},
            {-0.025295068,-0.026062917,-0.02749464,-0.028910755,-0.030068288,-0.030941108,-0.031581245,-0.03203114,-0.03234771,-0.032567959,-0.032719276,-0.032823041,-0.032894196,-0.032942761,-0.03297595,-0.032998605,-0.033014053,-0.033024583,-0.033031763,-0.033036654,-0.033039988,-0.03304226,-0.033043808,-0.033044862,-0.033045581},
            {-0.026438887,-0.027230743,-0.028683823,-0.030116749,-0.031286543,-0.032168012,-0.032814231,-0.033268284,-0.033587728,-0.033809952,-0.033962614,-0.034067296,-0.034139077,-0.034188069,-0.03422155,-0.034244402,-0.034259986,-0.034270608,-0.03427785,-0.034282785,-0.034286148,-0.034288439,-0.034290001,-0.034291065,-0.034291789},
            {-0.025860901,-0.026673159,-0.028143548,-0.029589772,-0.030769128,-0.031657282,-0.032308175,-0.032765412,-0.03308705,-0.033310779,-0.033464465,-0.033569845,-0.033642103,-0.03369142,-0.033725121,-0.033748125,-0.033763811,-0.033774503,-0.033781793,-0.03378676,-0.033790145,-0.033792452,-0.033794024,-0.033795095,-0.033795824},
            {-0.024348402,-0.025177232,-0.026661155,-0.028117561,-0.029304144,-0.03019731,-0.030851688,-0.03131129,-0.031634554,-0.031859397,-0.03201384,-0.032119736,-0.032192346,-0.032241901,-0.032275766,-0.032298881,-0.032314643,-0.032325387,-0.032332712,-0.032337703,-0.032341104,-0.032343422,-0.032345001,-0.032346077,-0.03234681}
            };
        private static double[,] bc1TableH34P_epsilon = {
            {101.51127867,	101.41044757,	101.33878187,	101.29315145,	101.26563262,	101.24910842,	101.23891818,	101.23263180,	101.22861237,	101.22600406,	101.22429889,	101.22316965,	101.22241386,	101.22190662,	101.22156396,	101.22133192,	101.22117455,	101.22106769,	101.22099501,	101.22094557,	101.22091192,	101.22088901,	101.22087340,	101.22086278,	101.22085554},
            {83.43608741,	83.36724897,	83.31480501,	83.28028701,	83.25907220,	83.24618254,	83.23817157,	83.23320327,	83.23001494,	83.22794065,	83.22658220,	83.22568145,	83.22507809,	83.22467291,	83.22439909,	83.22421362,	83.22408780,	83.22400236,	83.22394424,	83.22390471,	83.22387779,	83.22385947,	83.22384699,	83.22383849,	83.22383270},
            {68.11026549,	68.06841905,	68.03319933,	68.00921191,	67.99429811,	67.98522423,	67.97960281,	67.97613353,	67.97391833,	67.97248354,	67.97154726,	67.97092814,	67.97051427,	67.97023673,	67.97004937,	67.96992254,	67.96983656,	67.96977818,	67.96973848,	67.96971148,	67.96969311,	67.96968059,	67.96967207,	67.96966627,	67.96966232},
            {55.48263416,	55.46280623,	55.44220639,	55.42746474,	55.41824977,	55.41271556,	55.40935771,	55.40733222,	55.40606623,	55.40526112,	55.40474337,	55.40440480,	55.40418032,	55.40403068,	55.40393008,	55.40386218,	55.40381624,	55.40378509,	55.40376393,	55.40374955,	55.40373976,	55.40373310,	55.40372857,	55.40372548,	55.40372338},
            {45.03972329,	45.03799289,	45.02973193,	45.02296453,	45.01875539,	45.01637766,	45.01506290,	45.01435281,	45.01395769,	45.01373324,	45.01360287,	45.01352463,	45.01347622,	45.01344561,	45.01342583,	45.01341286,	45.01340426,	45.01339851,	45.01339464,	45.01339203,	45.01339027,	45.01338907,	45.01338825,	45.01338770,	45.01338732},
            {36.38774470,	36.40106537,	36.40324757,	36.40332801,	36.40347058,	36.40386457,	36.40435818,	36.40481954,	36.40520348,	36.40550021,	36.40571834,	36.40587470,	36.40598513,	36.40606200,	36.40611523,	36.40615189,	36.40617705,	36.40619426,	36.40620604,	36.40621407,	36.40621956,	36.40622330,	36.40622585,	36.40622758,	36.40622877},
            {29.20472276,	29.23075614,	29.24185480,	29.24783940,	29.25176636,	29.25458802,	29.25667466,	29.25817250,	29.25924800,	29.26000846,	29.26053721,	29.26090291,	29.26115519,	29.26132810,	29.26144660,	29.26152765,	29.26158299,	29.26162074,	29.26164650,	29.26166406,	29.26167603,	29.26168419,	29.26168975,	29.26169354,	29.26169612},
            {23.27320726,	23.31008552,	23.32883041,	23.33990930,	23.34712107,	23.35206092,	23.35554340,	23.35795243,	23.35963737,	23.36080723,	23.36161056,	23.36216147,	23.36253933,	23.36279730,	23.36297363,	23.36309400,	23.36317610,	23.36323206,	23.36327022,	23.36329622,	23.36331394,	23.36332601,	23.36333424,	23.36333985,	23.36334367},
            {18.36683804,	18.41311528,	18.43848918,	18.45399786,	18.46407657,	18.47087167,	18.47558040,	18.47879179,	18.48101435,	18.48254583,	18.48359191,	18.48430668,	18.48479570,	18.48512897,	18.48535651,	18.48551172,	18.48561751,	18.48568960,	18.48573874,	18.48577222,	18.48579504,	18.48581058,	18.48582117,	18.48582839,	18.48583331},
            {14.34239587,	14.39683898,	14.42794988,	14.44729280,	14.45985699,	14.46826362,	14.47403943,	14.47795008,	14.48064171,	14.48248898,	14.48374717,	14.48460517,	14.48519138,	14.48559052,	14.48586285,	14.48604853,	14.48617506,	14.48626126,	14.48632001,	14.48636003,	14.48638730,	14.48640588,	14.48641854,	14.48642717,	14.48643304},
            {11.06587762,	11.12740473,	11.16345589,	11.18609235,	11.20079061,	11.21058146,	11.21727439,	11.22178640,	11.22488164,	11.22700072,	11.22844154,	11.22942290,	11.23009283,	11.23054870,	11.23085962,	11.23107155,	11.23121594,	11.23131430,	11.23138133,	11.23142699,	11.23145810,	11.23147930,	11.23149374,	11.23150358,	11.23151028},
            {8.42398715,	8.49160309,	8.53185737,	8.55728242,	8.57378327,	8.58474197,	8.59220823,	8.59722718,	8.60066261,	8.60301078,	8.60460553,	8.60569084,	8.60643133,	8.60693502,	8.60727846,	8.60751252,	8.60767196,	8.60778056,	8.60785457,	8.60790498,	8.60793933,	8.60796273,	8.60797868,	8.60798954,	8.60799694},
            {6.31941989,	6.39218168,	6.43594454,	6.46368130,	6.48167020,	6.49359042,	6.50169229,	6.50712742,	6.51084192,	6.51337792,	6.51509883,	6.51626933,	6.51706763,	6.51761049,	6.51798057,	6.51823275,	6.51840452,	6.51852151,	6.51860124,	6.51865554,	6.51869254,	6.51871775,	6.51873492,	6.51874662,	6.51875459},
            {4.66759870,	4.74460785,	4.79122653,	4.82082849,	4.84001096,	4.85269927,	4.86130743,	4.86707341,	4.87100944,	4.87369442,	4.87551531,	4.87675330,	4.87759737,	4.87817125,	4.87856241,	4.87882894,	4.87901047,	4.87913411,	4.87921836,	4.87927574,	4.87931484,	4.87934147,	4.87935962,	4.87937198,	4.87938041},
            {3.38916871,	3.46959641,	3.51847899,	3.54954429,	3.56965616,	3.58293931,	3.59193800,	3.59795845,	3.60206453,	3.60486369,	3.60676115,	3.60805078,	3.60892986,	3.60952745,	3.60993474,	3.61021223,	3.61040122,	3.61052993,	3.61061764,	3.61067737,	3.61071807,	3.61074580,	3.61076469,	3.61077756,	3.61078633},
            {2.41499007,	2.49809419,	2.54872075,	2.58090002,	2.60171302,	2.61544184,	2.62473163,	2.63094105,	2.63517307,	2.63805663,	2.64001060,	2.64133832,	2.64224320,	2.64285827,	2.64327742,	2.64356299,	2.64375747,	2.64388992,	2.64398017,	2.64404164,	2.64408352,	2.64411205,	2.64413149,	2.64414473,	2.64415375},
            {1.68318740,	1.76833226,	1.82026604,	1.85326921,	1.87459525,	1.88864746,	1.89814715,	1.90449216,	1.90881424,	1.91175801,	1.91375223,	1.91510703,	1.91603026,	1.91665773,	1.91708532,	1.91737661,	1.91757499,	1.91771009,	1.91780214,	1.91786484,	1.91790756,	1.91793666,	1.91795649,	1.91796999,	1.91797920},
            {1.14103500,	1.22769671,	1.28058471,	1.31418037,	1.33587078,	1.35015038,	1.35979649,	1.36623554,	1.37061980,	1.37360500,	1.37562686,	1.37700023,	1.37793602,	1.37857198,	1.37900533,	1.37930055,	1.37950159,	1.37963850,	1.37973179,	1.37979532,	1.37983861,	1.37986811,	1.37988820,	1.37990189,	1.37991121},
            {0.74439721,	0.83216161,	0.88573027,	0.91974166,	0.94168411,	0.95611914,	0.96586437,	0.97236661,	0.97679244,	0.97980523,	0.98184543,	0.98323111,	0.98417521,	0.98481678,	0.98525394,	0.98555175,	0.98575455,	0.98589265,	0.98598675,	0.98605084,	0.98609451,	0.98612426,	0.98614453,	0.98615833,	0.98616774},
            {0.45712743,	0.54567971,	0.59972510,	0.63402240,	0.65613535,	0.67067403,	0.68048462,	0.68702815,	0.69148093,	0.69451153,	0.69656354,	0.69795711,	0.69890652,	0.69955169,	0.69999128,	0.70029074,	0.70049466,	0.70063352,	0.70072815,	0.70079259,	0.70083650,	0.70086641,	0.70088679,	0.70090067,	0.70091013},
            {0.25044527,	0.33955166,	0.39392484,	0.42841447,	0.45063978,	0.46524554,	0.47509776,	0.48166726,	0.48613685,	0.48917847,	0.49123773,	0.49263614,	0.49358881,	0.49423617,	0.49467724,	0.49497770,	0.49518231,	0.49532164,	0.49541658,	0.49548123,	0.49552529,	0.49555530,	0.49557575,	0.49558968,	0.49559917},
            {0.10261509,	0.19210258,	0.24669487,	0.28130936,	0.30360552,	0.31825243,	0.32812957,	0.33471431,	0.33919359,	0.34224149,	0.34430485,	0.34570598,	0.34666046,	0.34730904,	0.34775094,	0.34805196,	0.34825694,	0.34839653,	0.34849164,	0.34855642,	0.34860055,	0.34863062,	0.34865110,	0.34866506,	0.34867457},
            {-0.00229077,	0.08745079,	0.14218363,	0.17687487,	0.19921260,	0.21388256,	0.22377305,	0.23036563,	0.23484973,	0.23790067,	0.23996598,	0.24136838,	0.24232370,	0.24297284,	0.24341511,	0.24371639,	0.24392154,	0.24406124,	0.24415644,	0.24422127,	0.24426544,	0.24429553,	0.24431603,	0.24433000,	0.24433951},
            {-0.07601858,	0.01388615,	0.06870450,	0.10343940,	0.12579894,	0.14047989,	0.15037612,	0.15697171,	0.16145750,	0.16450939,	0.16657527,	0.16797801,	0.16893355,	0.16958282,	0.17002519,	0.17032652,	0.17053172,	0.17067145,	0.17076666,	0.17083150,	0.17087568,	0.17090578,	0.17092628,	0.17094025,	0.17094977},
            {-0.12736375,	-0.03735853,	0.01750838,	0.05226531,	0.07463403,	0.08931844,	0.09921574,	0.10581145,	0.11029703,	0.11334865,	0.11541428,	0.11681682,	0.11777222,	0.11842139,	0.11886368,	0.11916496,	0.11937012,	0.11950982,	0.11960502,	0.11966985,	0.11971402,	0.11974411,	0.11976461,	0.11977858,	0.11978810}
            };
        private static double[,] bc1TableH34A_epsilon = {   // need update
            {12.81320726,	12.81096474,	12.81419640,	12.81877418,	12.82293423,	12.82620709,	12.82865382,	12.83038925,	12.83161599,	12.83247154,	12.83306009,	12.83346398,	12.83374106,	12.83393022,	12.83405952,	12.83414779,	12.83420798,	12.83424901,	12.83427699,	12.83429605,	12.83430904,	12.83431789,	12.83432393,	12.83432804,	12.83433084},
            {10.19837961,	10.19481073,	10.19613677,	10.19899082,	10.20182043,	10.20412990,	10.20589027,	10.20715317,	10.20805219,	10.20868201,	10.20911656,	10.20941536,	10.20962061,	10.20976087,	10.20985679,	10.20992229,	10.20996698,	10.20999744,	10.21001822,	10.21003237,	10.21004202,	10.21004860,	10.21005308,	10.21005613,	10.21005821},
            {8.01218219,	8.00816567,	8.00833718,	8.01002495,	8.01190974,	8.01351666,	8.01476838,	8.01567746,	8.01632942,	8.01678832,	8.01710591,	8.01732473,	8.01747524,	8.01757818,	8.01764862,	8.01769675,	8.01772959,	8.01775198,	8.01776725,	8.01777766,	8.01778476,	8.01778959,	8.01779288,	8.01779513,	8.01779666},
            {6.24347975,	6.23948111,	6.23897298,	6.23987783,	6.24109688,	6.24219646,	6.24307557,	6.24372315,	6.24419148,	6.24452285,	6.24475296,	6.24491185,	6.24502130,	6.24509623,	6.24514754,	6.24518261,	6.24520654,	6.24522287,	6.24523401,	6.24524160,	6.24524677,	6.24525030,	6.24525270,	6.24525434,	6.24525545},
            {4.81498774,	4.81122854,	4.81031929,	4.81068407,	4.81142166,	4.81214613,	4.81274631,	4.81319666,	4.81352583,	4.81376027,	4.81392375,	4.81403693,	4.81411504,	4.81416857,	4.81420526,	4.81423035,	4.81424748,	4.81425917,	4.81426714,	4.81427257,	4.81427628,	4.81427880,	4.81428052,	4.81428170,	4.81428250},
            {3.66695241,	3.66352574,	3.66238064,	3.66236291,	3.66274383,	3.66318489,	3.66357210,	3.66387093,	3.66409277,	3.66425226,	3.66436412,	3.66444187,	3.66449565,	3.66453257,	3.66455791,	3.66457524,	3.66458709,	3.66459517,	3.66460068,	3.66460444,	3.66460701,	3.66460875,	3.66460995,	3.66461076,	3.66461131},
            {2.74998524,	2.74691409,	2.74562931,	2.74533162,	2.74544084,	2.74566248,	2.74588339,	2.74606330,	2.74620066,	2.74630103,	2.74637214,	2.74642187,	2.74645642,	2.74648020,	2.74649654,	2.74650775,	2.74651540,	2.74652063,	2.74652420,	2.74652664,	2.74652830,	2.74652943,	2.74653020,	2.74653072,	2.74653108},
            {2.02841395,	2.02567720,	2.02430407,	2.02379257,	2.02368838,	2.02373576,	2.02382386,	2.02390850,	2.02397803,	2.02403089,	2.02406920,	2.02409639,	2.02411545,	2.02412864,	2.02413775,	2.02414401,	2.02414829,	2.02415122,	2.02415323,	2.02415459,	2.02415552,	2.02415616,	2.02415659,	2.02415689,	2.02415709},
            {1.46573214,	1.46328240,	1.46184044,	1.46115350,	1.46087298,	1.46077599,	1.46075389,	1.46075941,	1.46077258,	1.46078593,	1.46079698,	1.46080541,	1.46081159,	1.46081598,	1.46081907,	1.46082121,	1.46082269,	1.46082371,	1.46082440,	1.46082488,	1.46082521,	1.46082543,	1.46082558,	1.46082568,	1.46082575},
            {1.03571308,	1.03348475,	1.03197270,	1.03113083,	1.03069752,	1.03047626,	1.03035963,	1.03029738,	1.03026233,	1.03024190,	1.03022965,	1.03022206,	1.03021723,	1.03021410,	1.03021204,	1.03021067,	1.03020976,	1.03020914,	1.03020872,	1.03020844,	1.03020825,	1.03020812,	1.03020803,	1.03020797,	1.03020793},
            {0.71348368,	0.71140283,	0.70980692,	0.70881888,	0.70824697,	0.70791470,	0.70771424,	0.70759216,	0.70751464,	0.70746451,	0.70743179,	0.70741013,	0.70739564,	0.70738591,	0.70737934,	0.70737489,	0.70737187,	0.70736983,	0.70736843,	0.70736748,	0.70736684,	0.70736640,	0.70736610,	0.70736590,	0.70736576},
            {0.47733015,	0.47532301,	0.47362450,	0.47249319,	0.47179185,	0.47135795,	0.47108152,	0.47090553,	0.47078988,	0.47071314,	0.47066210,	0.47062787,	0.47060476,	0.47058914,	0.47057854,	0.47057134,	0.47056645,	0.47056312,	0.47056086,	0.47055932,	0.47055827,	0.47055755,	0.47055706,	0.47055673,	0.47055651},
            {0.30851902,	0.30651967,	0.30470131,	0.30342866,	0.30260552,	0.30207794,	0.30173225,	0.30150742,	0.30135737,	0.30125668,	0.30118918,	0.30114367,	0.30111281,	0.30109192,	0.30107771,	0.30106805,	0.30106148,	0.30105700,	0.30105396,	0.30105188,	0.30105047,	0.30104951,	0.30104885,	0.30104841,	0.30104810},
            {0.19118943,	0.18914578,	0.18719650,	0.18578704,	0.18485068,	0.18423766,	0.18382946,	0.18356083,	0.18338002,	0.18325799,	0.18317585,	0.18312031,	0.18308257,	0.18305699,	0.18303958,	0.18302773,	0.18301967,	0.18301418,	0.18301044,	0.18300789,	0.18300616,	0.18300498,	0.18300417,	0.18300363,	0.18300325},
            {0.11190879,	0.10978541,	0.10770233,	0.10616443,	0.10512522,	0.10443585,	0.10397230,	0.10366510,	0.10345733,	0.10331660,	0.10322166,	0.10315736,	0.10311363,	0.10308395,	0.10306375,	0.10305000,	0.10304063,	0.10303426,	0.10302992,	0.10302696,	0.10302495,	0.10302358,	0.10302264,	0.10302200,	0.10302157},
            {0.06001158,	0.05778955,	0.05557786,	0.05392383,	0.05279404,	0.05203833,	0.05152707,	0.05118678,	0.05095593,	0.05079926,	0.05069341,	0.05062164,	0.05057281,	0.05053965,	0.05051707,	0.05050170,	0.05049123,	0.05048411,	0.05047925,	0.05047594,	0.05047369,	0.05047216,	0.05047111,	0.05047040,	0.05046991},
            {0.02719286,	0.02486692,	0.02253804,	0.02078284,	0.01957575,	0.01876406,	0.01821281,	0.01784491,	0.01759485,	0.01742492,	0.01731002,	0.01723207,	0.01717900,	0.01714296,	0.01711841,	0.01710169,	0.01709031,	0.01708256,	0.01707728,	0.01707369,	0.01707124,	0.01706957,	0.01706843,	0.01706765,	0.01706713},
            {0.00728910,	0.00486393,	0.00243314,	0.00059288,	-0.00067813,	-0.00153567,	-0.00211950,	-0.00250982,	-0.00277542,	-0.00295607,	-0.00307829,	-0.00316124,	-0.00321772,	-0.00325609,	-0.00328222,	-0.00330002,	-0.00331214,	-0.00332040,	-0.00332602,	-0.00332985,	-0.00333246,	-0.00333424,	-0.00333545,	-0.00333627,	-0.00333683},
            {-0.00416567,	-0.00667926,	-0.00919520,	-0.01110471,	-0.01242704,	-0.01332112,	-0.01393079,	-0.01433883,	-0.01461671,	-0.01480581,	-0.01493379,	-0.01502067,	-0.01507984,	-0.01512004,	-0.01514742,	-0.01516607,	-0.01517877,	-0.01518742,	-0.01519331,	-0.01519732,	-0.01520006,	-0.01520192,	-0.01520319,	-0.01520405,	-0.01520464},
            {-0.01028112,	-0.01286983,	-0.01545478,	-0.01741923,	-0.01878185,	-0.01970442,	-0.02033414,	-0.02075591,	-0.02104328,	-0.02123890,	-0.02137133,	-0.02146124,	-0.02152248,	-0.02156409,	-0.02159243,	-0.02161174,	-0.02162488,	-0.02163384,	-0.02163994,	-0.02164409,	-0.02164692,	-0.02164885,	-0.02165016,	-0.02165106,	-0.02165167},
            {-0.01307505,	-0.01572582,	-0.01836562,	-0.02037299,	-0.02176675,	-0.02271122,	-0.02335630,	-0.02378856,	-0.02408317,	-0.02428376,	-0.02441957,	-0.02451178,	-0.02457460,	-0.02461728,	-0.02464635,	-0.02466616,	-0.02467965,	-0.02468883,	-0.02469509,	-0.02469935,	-0.02470225,	-0.02470423,	-0.02470558,	-0.02470650,	-0.02470712},
            {-0.01379764,	-0.01649875,	-0.01918159,	-0.02122205,	-0.02263960,	-0.02360069,	-0.02425740,	-0.02469757,	-0.02499762,	-0.02520195,	-0.02534031,	-0.02543426,	-0.02549826,	-0.02554174,	-0.02557137,	-0.02559155,	-0.02560529,	-0.02561464,	-0.02562102,	-0.02562536,	-0.02562832,	-0.02563034,	-0.02563171,	-0.02563265,	-0.02563328},
            {-0.01326170,	-0.01600291,	-0.01871896,	-0.02078456,	-0.02222000,	-0.02319352,	-0.02385888,	-0.02430493,	-0.02460903,	-0.02481612,	-0.02495636,	-0.02505159,	-0.02511647,	-0.02516055,	-0.02519058,	-0.02521104,	-0.02522497,	-0.02523445,	-0.02524091,	-0.02524532,	-0.02524832,	-0.02525036,	-0.02525175,	-0.02525270,	-0.02525334},
            {-0.01202951,	-0.01480197,	-0.01754320,	-0.01962755,	-0.02107621,	-0.02205886,	-0.02273055,	-0.02318088,	-0.02348792,	-0.02369703,	-0.02383864,	-0.02393480,	-0.02400031,	-0.02404482,	-0.02407515,	-0.02409580,	-0.02410987,	-0.02411945,	-0.02412597,	-0.02413042,	-0.02413345,	-0.02413551,	-0.02413692,	-0.02413787,	-0.02413853},
            {-0.01048007,	-0.01327647,	-0.01603648,	-0.01813461,	-0.01959288,	-0.02058213,	-0.02125836,	-0.02171177,	-0.02202092,	-0.02223147,	-0.02237405,	-0.02247088,	-0.02253684,	-0.02258166,	-0.02261219,	-0.02263299,	-0.02264716,	-0.02265680,	-0.02266338,	-0.02266785,	-0.02267090,	-0.02267298,	-0.02267439,	-0.02267536,	-0.02267601}
            };
        private static double[,] bc1TableL12P_epsilon = {
            {50.10745187,50.09847841,50.09250112,50.08845774,50.08574839,50.08392894,50.08268718,50.08185389,50.08128497,50.08089704,50.08063409,50.0804554,50.08033361,50.08025083,50.08019441,50.08015598,50.08012981,50.08011198,50.08009984,50.08009156,50.08008593,50.08008209,50.08007947,50.08007769,50.08007648},
            {41.0613293,41.05358551,41.04839911,41.04487668,41.04250961,41.0409168,41.03982818,41.03909693,41.03859735,41.03825654,41.03802545,41.03786838,41.03776131,41.03768853,41.03763892,41.03760513,41.03758211,41.03756644,41.03755576,41.03754848,41.03754352,41.03754015,41.03753785,41.03753628,41.03753521},
            {33.38715511,33.38049718,33.37601568,33.37296085,33.3709026,33.36951504,33.36856548,33.36792708,33.36749065,33.3671928,33.36699079,33.36685345,33.36675982,33.36669616,33.36665278,33.36662322,33.36660309,33.36658938,33.36658003,33.36657367,33.36656933,33.36656638,33.36656437,33.366563,33.36656206},
            {27.05959749,27.0538804,27.05001441,27.04737027,27.04558444,27.04437849,27.04355225,27.0429963,27.04261603,27.0423564,27.04218027,27.0420605,27.04197884,27.04192332,27.04188548,27.04185969,27.04184213,27.04183017,27.04182202,27.04181647,27.04181268,27.04181011,27.04180835,27.04180716,27.04180634},
            {21.82492944,21.82004577,21.81672864,21.81445257,21.81291181,21.81186969,21.8111549,21.81067357,21.81034417,21.81011919,21.80996652,21.80986269,21.80979189,21.80974375,21.80971094,21.80968858,21.80967335,21.80966298,21.80965591,21.80965109,21.80964781,21.80964558,21.80964406,21.80964302,21.80964231},
            {17.49055168,17.48642214,17.48360432,17.4816645,17.4803483,17.47945663,17.47884436,17.47843175,17.47814922,17.47795619,17.47782517,17.47773605,17.47767528,17.47763395,17.47760577,17.47758658,17.4775735,17.47756459,17.47755853,17.47755439,17.47755158,17.47754966,17.47754835,17.47754746,17.47754685},
            {13.90035119,13.89691551,13.89455881,13.89293045,13.89182274,13.89107099,13.89055417,13.89020559,13.88996677,13.88980354,13.88969272,13.88961732,13.8895659,13.88953093,13.88950708,13.88949084,13.88947977,13.88947223,13.8894671,13.8894636,13.88946122,13.88945959,13.88945849,13.88945773,13.88945722},
            {10.95010902,10.94731204,10.94538068,10.94404009,10.94312529,10.94250312,10.94207475,10.94178555,10.94158728,10.9414517,10.94135962,10.94129696,10.94125421,10.94122514,10.94120532,10.94119182,10.94118262,10.94117635,10.94117208,10.94116917,10.94116719,10.94116584,10.94116492,10.94116429,10.94116387},
            {8.529788545,8.527577748,8.526036842,8.524960557,8.524222981,8.523719917,8.523372879,8.523138273,8.522977289,8.522867137,8.522792296,8.522741355,8.522706598,8.522682955,8.522666835,8.522655849,8.522648365,8.522643268,8.522639795,8.522637429,8.522635816,8.522634718,8.52263397,8.52263346,8.522633113},
            {6.568319607,6.566634761,6.56544373,6.564604103,6.56402516,6.563628671,6.563354398,6.563168636,6.563041008,6.562953604,6.562894185,6.562853724,6.56282611,6.562807323,6.562794512,6.562785781,6.562779833,6.562775781,6.56277302,6.562771139,6.562769858,6.562768984,6.56276839,6.562767984,6.562767708},
            {4.996565518,4.995339292,4.994452545,4.993818385,4.993377012,4.993072877,4.992861627,4.992718156,4.992619401,4.992551685,4.992505611,4.992474219,4.992452786,4.992438201,4.992428253,4.992421472,4.992416852,4.992413705,4.992411561,4.9924101,4.992409104,4.992408426,4.992407964,4.992407649,4.992407435},
            {3.753515335,3.75267557,3.752044272,3.751582164,3.751255784,3.751028754,3.750870079,3.750761867,3.750687176,3.750635864,3.750600907,3.75057707,3.750560785,3.750549699,3.750542135,3.750536979,3.750533465,3.750531072,3.75052944,3.750528329,3.750527572,3.750527056,3.750526704,3.750526465,3.750526302},
            {2.784835893,2.78430982,2.783884899,2.783561331,2.783327334,2.78316215,2.783045598,2.782965614,2.782910177,2.782871987,2.782845921,2.782828123,2.782815954,2.782807665,2.782802008,2.782798149,2.78279552,2.782793729,2.782792508,2.782791676,2.782791109,2.782790723,2.78279046,2.78279028,2.782790158},
            {2.042417105,2.042135947,2.04187126,2.041654831,2.041492074,2.041374488,2.041290309,2.041232,2.041191338,2.041163212,2.041143962,2.041130795,2.041121781,2.041115635,2.041111438,2.041108575,2.041106623,2.041105293,2.041104387,2.041103769,2.041103348,2.041103061,2.041102866,2.041102733,2.041102642},
            {1.481777041,1.481680723,1.481536208,1.481399762,1.481290014,1.481207762,1.481147578,1.481105314,1.481075582,1.481054897,1.481040686,1.481030939,1.481024255,1.481019693,1.481016576,1.481014447,1.481012996,1.481012007,1.481011332,1.481010873,1.48101056,1.481010346,1.481010201,1.481010102,1.481010034},
            {1.064521222,1.064560164,1.064502966,1.064424332,1.064352752,1.064295874,1.064252887,1.064222109,1.064200193,1.064184826,1.064174213,1.06416691,1.06416189,1.064158458,1.064156111,1.064154507,1.064153413,1.064152667,1.064152158,1.064151812,1.064151575,1.064151414,1.064151305,1.06415123,1.064151179},
            {0.757610177,0.75774515,0.757749434,0.757711254,0.757666261,0.757627,0.757595924,0.757573089,0.757556572,0.757544875,0.757536745,0.757531127,0.757527255,0.757524602,0.757522786,0.757521544,0.757520696,0.757520117,0.757519723,0.757519454,0.75751927,0.757519146,0.75751906,0.757519002,0.757518963},
            {0.534557466,0.53475838,0.534804467,0.534793584,0.534766431,0.534738941,0.534715802,0.534698248,0.534685317,0.534676055,0.53466957,0.534665068,0.534661956,0.53465982,0.534658354,0.534657351,0.534656667,0.534656199,0.53465588,0.534655663,0.534655514,0.534655413,0.534655345,0.534655298,0.534655266},
            {0.374496398,0.374741236,0.37481485,0.374821781,0.37480619,0.374786292,0.374768254,0.374754085,0.374743447,0.374735741,0.374730307,0.374726518,0.37472389,0.374722083,0.374720842,0.374719991,0.37471941,0.374719014,0.374718743,0.374718558,0.374718432,0.374718347,0.374718288,0.374718248,0.374718221},
            {0.261048881,0.261322396,0.261413758,0.26143206,0.261423791,0.261408674,0.261393834,0.261381782,0.261372575,0.261365838,0.261361059,0.261357713,0.261355386,0.261353784,0.261352682,0.261351926,0.26135141,0.261351057,0.261350816,0.261350652,0.26135054,0.261350463,0.261350411,0.261350376,0.261350352},
            {0.181438535,0.181730652,0.181833382,0.181858891,0.181855227,0.181843097,0.181830247,0.181819507,0.181811186,0.181805048,0.181800672,0.181797599,0.181795458,0.181793981,0.181792965,0.181792268,0.181791791,0.181791465,0.181791243,0.181791091,0.181790988,0.181790917,0.181790869,0.181790836,0.181790814},
            {0.125968802,0.126273043,0.126383095,0.126413202,0.126412452,0.126402202,0.126390598,0.126380677,0.126372908,0.126367142,0.126363017,0.126360114,0.126358088,0.12635669,0.126355727,0.126355066,0.126354614,0.126354305,0.126354094,0.12635395,0.126353851,0.126353785,0.126353739,0.126353708,0.126353687},
            {0.087491731,0.087803968,0.087918803,0.087951888,0.087953013,0.087943965,0.087933156,0.087923757,0.087916337,0.087910808,0.087906841,0.087904045,0.087902092,0.087900743,0.087899813,0.087899176,0.087898739,0.08789844,0.087898237,0.087898098,0.087898003,0.087897938,0.087897894,0.087897864,0.087897844},
            {0.060873005,0.061190597,0.061308611,0.061343663,0.061346019,0.061337759,0.061327467,0.061318407,0.061311215,0.061305838,0.061301975,0.061299248,0.061297342,0.061296025,0.061295117,0.061294494,0.061294068,0.061293776,0.061293577,0.061293441,0.061293349,0.061293285,0.061293242,0.061293213,0.061293193},
            {0.042488294,0.042809523,0.042929686,0.042966062,0.042969244,0.04296151,0.042951565,0.04294273,0.042935689,0.042930415,0.04292662,0.042923939,0.042922065,0.042920769,0.042919876,0.042919262,0.042918842,0.042918555,0.042918359,0.042918226,0.042918134,0.042918072,0.04291803,0.042918001,0.042917981}
            };
        private static double[,] bc1TableL12A_epsilon = {
            {6.08787264,6.088024794,6.08818263,6.088316073,6.088417946,6.088492114,6.088545439,6.088582471,6.088608335,6.088626243,6.088638507,6.0886469,6.088652647,6.088656566,6.088659243,6.088661069,6.088662314,6.088663163,6.088663741,6.088664135,6.088664404,6.088664586,6.088664711,6.088664796,6.088664854},
            {4.797438888,4.797485555,4.797561634,4.797634341,4.797692976,4.797736932,4.797769085,4.797791653,4.797807523,4.797818561,4.797826143,4.797831342,4.797834907,4.79783734,4.797839003,4.797840138,4.797840911,4.797841439,4.797841799,4.797842044,4.797842211,4.797842324,4.797842402,4.797842455,4.797842491},
            {3.723874078,3.723847155,3.723864404,3.723892676,3.723919367,3.723940867,3.72395722,3.723968968,3.723977349,3.723983233,3.723987299,3.723990098,3.723992023,3.723993339,3.723994239,3.723994854,3.723995274,3.72399556,3.723995756,3.723995889,3.723995979,3.723996041,3.723996083,3.723996112,3.723996131},
            {2.861333968,2.861258086,2.861234573,2.86123142,2.861235251,2.861240566,2.861245481,2.861249372,2.861252304,2.861254433,2.861255935,2.861256984,2.861257712,2.861258212,2.861258556,2.861258792,2.861258953,2.861259063,2.861259138,2.861259189,2.861259224,2.861259248,2.861259264,2.861259275,2.861259282},
            {2.171198317,2.17109041,2.171038714,2.17101326,2.171000636,2.1709942,2.170990766,2.170988902,2.170987835,2.170987203,2.170986819,2.170986578,2.170986424,2.170986323,2.170986257,2.170986213,2.170986183,2.170986163,2.170986149,2.17098614,2.170986134,2.17098613,2.170986127,2.170986125,2.170986123},
            {1.623401377,1.623272167,1.623200437,1.623158672,1.623133827,1.623118588,1.623108864,1.62310265,1.623098551,1.623095825,1.623094008,1.623092787,1.623091962,1.623091405,1.623091026,1.623090769,1.623090594,1.623090475,1.623090394,1.623090339,1.623090301,1.623090276,1.623090258,1.623090246,1.623090238},
            {1.192844048,1.192699174,1.19261194,1.19255729,1.192522691,1.192500382,1.192485588,1.192475859,1.192469309,1.192464885,1.192461907,1.192459892,1.192458523,1.192457594,1.192456962,1.192456532,1.192456239,1.19245604,1.192455904,1.192455812,1.192455749,1.192455706,1.192455677,1.192455657,1.192455643},
            {0.860813901,0.860655032,0.86055404,0.860487983,0.860444757,0.860416198,0.860396924,0.860384089,0.860375371,0.860369449,0.860365444,0.860362727,0.860360877,0.86035962,0.860358765,0.860358182,0.860357785,0.860357515,0.860357331,0.860357206,0.86035712,0.860357062,0.860357022,0.860356995,0.860356977},
            {0.608146709,0.607972552,0.607857459,0.607780003,0.607728263,0.607693581,0.607669937,0.60765408,0.607643259,0.607635882,0.607630882,0.607627485,0.60762517,0.607623596,0.607622524,0.607621793,0.607621296,0.607620957,0.607620726,0.607620569,0.607620462,0.607620389,0.607620339,0.607620305,0.607620282},
            {0.420456473,0.420264218,0.420133634,0.420044059,0.419983426,0.419942413,0.419914277,0.419895328,0.419882359,0.4198735,0.419867488,0.419863399,0.419860611,0.419858715,0.419857422,0.419856542,0.419855942,0.419855533,0.419855255,0.419855065,0.419854936,0.419854848,0.419854788,0.419854747,0.419854719},
            {0.28419177,0.283978365,0.28383072,0.283728178,0.283658183,0.283610568,0.283577778,0.283555637,0.283540456,0.283530073,0.283523022,0.283518223,0.28351495,0.283512723,0.283511205,0.283510171,0.283509466,0.283508986,0.283508659,0.283508436,0.283508285,0.283508181,0.283508111,0.283508063,0.28350803},
            {0.187640473,0.187403663,0.18723791,0.187121906,0.187042313,0.186987983,0.186950483,0.186925122,0.186907714,0.186895801,0.186887705,0.186882195,0.186878434,0.186875876,0.186874132,0.186872944,0.186872134,0.186871582,0.186871207,0.186870951,0.186870776,0.186870657,0.186870576,0.186870521,0.186870484},
            {0.120955317,0.120694246,0.120510254,0.120380905,0.120291891,0.12023101,0.120188931,0.120160448,0.120140886,0.120127492,0.120118388,0.12011219,0.12010796,0.120105082,0.12010312,0.120101783,0.120100872,0.120100251,0.120099828,0.12009954,0.120099344,0.12009921,0.120099119,0.120099057,0.120099015},
            {0.076121152,0.075836526,0.075635183,0.075493286,0.075395476,0.075328506,0.075282185,0.075250814,0.075229262,0.075214503,0.075204469,0.075197637,0.075192974,0.075189802,0.075187639,0.075186165,0.07518516,0.075184476,0.07518401,0.075183692,0.075183476,0.075183328,0.075183228,0.075183159,0.075183113},
            {0.046681993,0.046375786,0.046158772,0.046005639,0.045899997,0.045827623,0.045777546,0.045743623,0.045720314,0.045704349,0.045693495,0.045686104,0.04568106,0.045677628,0.045675287,0.045673692,0.045672605,0.045671865,0.045671361,0.045671017,0.045670783,0.045670624,0.045670515,0.045670441,0.04567039},
            {0.027789363,0.027464312,0.027233763,0.027070991,0.026958656,0.026881678,0.026828406,0.026792315,0.026767513,0.026750526,0.026738976,0.026731111,0.026725743,0.026722091,0.026719601,0.026717903,0.026716747,0.026715959,0.026715422,0.026715057,0.026714807,0.026714638,0.026714522,0.026714443,0.026714389},
            {0.015971056,0.01563017,0.015388345,0.015217583,0.015099721,0.015018948,0.014963047,0.014925173,0.014899146,0.014881319,0.014869198,0.014860944,0.014855311,0.014851478,0.014848864,0.014847083,0.014845869,0.014845042,0.014844479,0.014844095,0.014843834,0.014843656,0.014843534,0.014843452,0.014843395},
            {0.008833835,0.008480119,0.008229219,0.008052057,0.007929778,0.00784598,0.007787985,0.007748693,0.007721691,0.007703197,0.007690622,0.007682059,0.007676215,0.007672238,0.007669527,0.007667678,0.007666419,0.007665562,0.007664977,0.007664579,0.007664308,0.007664123,0.007663997,0.007663911,0.007663853},
            {0.004697001,0.00433326,0.004075312,0.003893195,0.003767506,0.003681375,0.003621768,0.003581384,0.003553632,0.003534624,0.003521701,0.0035129,0.003506893,0.003502807,0.00350002,0.00349812,0.003496826,0.003495945,0.003495344,0.003494935,0.003494656,0.003494466,0.003494337,0.003494249,0.003494189},
            {0.002391335,0.002020021,0.00175677,0.001570938,0.001442696,0.001354821,0.001294009,0.00125281,0.001224499,0.001205107,0.001191923,0.001182945,0.001176818,0.001172649,0.001169806,0.001167868,0.001166548,0.001165649,0.001165036,0.001164619,0.001164334,0.001164141,0.001164009,0.001163919,0.001163857},
            {0.001147619,0.000770733,0.000503594,0.000315042,0.000184936,9.57871E-05,3.40962E-05,-7.69724E-06,-3.64167E-05,-5.60872E-05,-6.9461E-05,-7.85681E-05,-8.47839E-05,-8.90129E-05,-9.18967E-05,-9.38623E-05,-9.52013E-05,-9.61134E-05,-9.6735E-05,-9.71583E-05,-9.74468E-05,-9.76434E-05,-9.77773E-05,-9.78685E-05,-9.79307E-05},
            {0.000495732,0.000114823,-0.000155116,-0.000345623,-0.00047707,-0.000567132,-0.000629454,-0.000671674,-0.000700686,-0.000720556,-0.000734066,-0.000743266,-0.000749545,-0.000753817,-0.00075673,-0.000758716,-0.000760068,-0.00076099,-0.000761617,-0.000762045,-0.000762337,-0.000762535,-0.00076267,-0.000762763,-0.000762825},
            {0.00016526,-0.000218518,-0.000490451,-0.000682348,-0.000814747,-0.000905459,-0.000968228,-0.001010751,-0.00103997,-0.001059983,-0.00107359,-0.001082855,-0.001089179,-0.001093481,-0.001096415,-0.001098415,-0.001099777,-0.001100705,-0.001101338,-0.001101768,-0.001102062,-0.001102262,-0.001102398,-0.001102491,-0.001102554},
            {7.04471E-06,-0.000378763,-0.000652105,-0.000844984,-0.000978055,-0.001069225,-0.00113231,-0.001175046,-0.001204412,-0.001224525,-0.0012382,-0.001247511,-0.001253867,-0.001258191,-0.001261139,-0.001263149,-0.001264518,-0.001265451,-0.001266086,-0.001266519,-0.001266814,-0.001267015,-0.001267152,-0.001267245,-0.001267309},
            {-5.9115E-05,-0.000446351,-0.000720684,-0.000914254,-0.001047797,-0.001139288,-0.001202595,-0.001245481,-0.00127495,-0.001295134,-0.001308856,-0.0013182,-0.001324578,-0.001328917,-0.001331876,-0.001333892,-0.001335266,-0.001336202,-0.00133684,-0.001337274,-0.00133757,-0.001337772,-0.001337909,-0.001338003,-0.001338067}
            };
        private static double[,] bc1TableL34P_epsilon = {
            {48.6929658,48.67496253,48.66319056,48.65535969,48.65018379,48.64674401,48.64441437,48.64285966,48.64180231,48.6410833,48.64059685,48.6402667,48.64004189,48.63988918,48.63978515,48.6397143,48.63966606,48.63963321,48.63961083,48.63959559,48.6395852,48.63957813,48.63957331,48.63957002,48.63956779},
            {39.54165921,39.52730208,39.51787547,39.5115908,39.50743173,39.50466579,39.50279175,39.50154079,39.50068989,39.50011121,39.49971968,39.49945394,39.49927298,39.49915006,39.49906632,39.49900929,39.49897046,39.49894402,39.498926,39.49891373,39.49890537,39.49889967,39.49889579,39.49889315,39.49889135},
            {31.77531378,31.76421622,31.75690007,31.75201374,31.74877775,31.74662519,31.74516669,31.74419314,31.74353097,31.74308066,31.742776,31.74256923,31.74242843,31.74233279,31.74226764,31.74222326,31.74219305,31.74217247,31.74215846,31.74214891,31.7421424,31.74213797,31.74213496,31.7421329,31.7421315},
            {25.38189092,25.37362142,25.36814485,25.3644818,25.36205554,25.36044209,25.35934933,25.3586202,25.35812442,25.35778735,25.35755934,25.35740461,25.35729926,25.3572277,25.35717895,25.35714576,25.35712315,25.35710776,25.35709727,25.35709013,25.35708526,25.35708195,25.35707969,25.35707815,25.35707711},
            {20.1162974,20.1104875,20.10661582,20.10402265,20.10230591,20.10116553,20.10039403,20.09987973,20.09953029,20.09929284,20.09913227,20.09902335,20.09894919,20.09889883,20.09886453,20.09884117,20.09882526,20.09881443,20.09880705,20.09880203,20.0987986,20.09879627,20.09879468,20.0987936,20.09879286},
            {15.79303776,15.78936212,15.78688552,15.78522378,15.78412547,15.78339779,15.78290673,15.78258006,15.78235846,15.78220806,15.78210644,15.78203755,15.78199066,15.78195883,15.78193716,15.7819224,15.78191235,15.78190551,15.78190084,15.78189767,15.78189551,15.78189403,15.78189303,15.78189235,15.78189188},
            {12.25987615,12.25804013,12.25676663,12.25590859,12.2553442,12.25497296,12.25472418,12.25455965,12.25444853,12.25437337,12.25432271,12.25428842,12.25426512,12.25424931,12.25423855,12.25423122,12.25422624,12.25422284,12.25422053,12.25421896,12.25421789,12.25421716,12.25421666,12.25421632,12.25421609},
            {9.411083654,9.410802472,9.410545104,9.41036564,9.410251968,9.410181601,9.410137332,9.410109658,9.410091807,9.410080154,9.410072506,9.410067427,9.410064022,9.410061734,9.410060187,9.410059139,9.410058427,9.410057944,9.410057616,9.410057392,9.41005724,9.410057137,9.410057066,9.410057018,9.410056985},
            {7.13047536,7.131485728,7.132070821,7.132453258,7.1327125,7.132890935,7.133015719,7.133101145,7.133160353,7.133201171,7.133229055,7.133248106,7.13326114,7.133270022,7.133276086,7.133280222,7.133283041,7.133284962,7.133286271,7.133287163,7.133287771,7.133288185,7.133288468,7.13328866,7.133288791},
            {5.335564537,5.337615658,5.338877554,5.339710451,5.340268207,5.340645604,5.340905482,5.341081246,5.341201984,5.341284689,5.341340933,5.341379243,5.341405395,5.341423191,5.341435327,5.3414436,5.341449236,5.341453075,5.341455692,5.341457474,5.341458688,5.341459516,5.34146008,5.341460464,5.341460725},
            {3.943667149,3.946532159,3.948321151,3.949503829,3.950292893,3.950824232,3.951188527,3.951434066,3.951602306,3.951717337,3.951795463,3.951848629,3.951884901,3.951909572,3.951926392,3.951937855,3.951945664,3.951950982,3.951954607,3.951957076,3.951958758,3.951959904,3.951960684,3.951961216,3.951961579},
            {2.880392441,2.883874765,2.886061481,2.887507092,2.888469556,2.889116075,2.88955839,2.889856014,2.890059689,2.890198825,2.890293262,2.890357501,2.890401313,2.890431106,2.890451417,2.890465257,2.890474684,2.890481104,2.890485479,2.89048846,2.89049049,2.890491874,2.890492816,2.890493458,2.890493896},
            {2.080262125,2.084198861,2.086676539,2.088313614,2.08940192,2.090131826,2.090630529,2.090965754,2.091194988,2.0913515,2.091457691,2.091529906,2.091579149,2.091612632,2.091635455,2.091651007,2.0916616,2.091668814,2.09167373,2.091677078,2.091679359,2.091680914,2.091681972,2.091682694,2.091683185},
            {1.487312792,1.491574525,1.494258803,1.496031088,1.4972079,1.497996283,1.498534448,1.498895947,1.499143024,1.499311658,1.499426045,1.49950382,1.499556848,1.499592901,1.499617475,1.499634219,1.499645623,1.49965339,1.499658683,1.499662287,1.499664744,1.499666417,1.499667557,1.499668334,1.499668863},
            {1.053298487,1.057787344,1.06061483,1.062480247,1.063717735,1.06454607,1.065111128,1.065490503,1.065749705,1.065926568,1.066046517,1.066128063,1.066183657,1.066221453,1.066247214,1.066264767,1.066276721,1.066284862,1.06629041,1.066294189,1.066296764,1.066298518,1.066299713,1.066300527,1.066301081},
            {0.739335811,0.743980275,0.746904986,0.748833179,0.750111344,0.750966355,0.75154932,0.751940572,0.752207819,0.752390138,0.75251377,0.752597813,0.752655106,0.752694055,0.752720602,0.752738689,0.752751007,0.752759396,0.752765113,0.752769007,0.75277166,0.752773467,0.752774698,0.752775537,0.752776109},
            {0.514237533,0.518986724,0.521976193,0.523945853,0.525250714,0.526123151,0.526717771,0.527116736,0.527389198,0.527575048,0.527701064,0.527786721,0.527845112,0.527884807,0.52791186,0.527930293,0.527942846,0.527951395,0.527957221,0.527961189,0.527963893,0.527965734,0.527966989,0.527967844,0.527968426},
            {0.354229102,0.35904737,0.362079033,0.364075442,0.365397389,0.366280912,0.366882916,0.367286752,0.3675625,0.367750573,0.367878086,0.367964757,0.368023837,0.368064,0.368091371,0.36811002,0.368122721,0.368131371,0.368137265,0.368141279,0.368144015,0.368145878,0.368147148,0.368148013,0.368148602},
            {0.241455455,0.24631843,0.249377013,0.251390284,0.252722898,0.253613292,0.254219847,0.254626673,0.254904433,0.255093864,0.255222291,0.25530958,0.25536908,0.255409527,0.255437093,0.255455874,0.255468664,0.255477375,0.255483311,0.255487354,0.255490108,0.255491985,0.255493263,0.255494134,0.255494728},
            {0.162621264,0.167512817,0.170588335,0.172612068,0.173951226,0.174845798,0.175455103,0.175863726,0.176142691,0.176332934,0.176461906,0.176549563,0.176609314,0.17664993,0.176677611,0.17669647,0.176709314,0.176718061,0.176724022,0.176728081,0.176730847,0.176732732,0.176734015,0.17673489,0.176735486},
            {0.107872898,0.112782657,0.115868785,0.117898975,0.119242123,0.120139216,0.120750167,0.121159862,0.121439541,0.121630264,0.121759558,0.121847433,0.12190733,0.121948046,0.121975795,0.1219947,0.122007576,0.122016344,0.122022319,0.122026388,0.122029161,0.12203105,0.122032337,0.122033214,0.122033811},
            {0.070029752,0.074951154,0.078043957,0.080078149,0.081423736,0.082322355,0.082934295,0.083344628,0.083624732,0.083815738,0.083945223,0.084033225,0.084093209,0.084133984,0.084161773,0.084180705,0.084193599,0.08420238,0.084208363,0.084212439,0.084215215,0.084217107,0.084218396,0.084219274,0.084219872},
            {0.043948398,0.048877306,0.051974345,0.05401104,0.055358133,0.056257683,0.056870221,0.057280938,0.057561296,0.057752472,0.057882069,0.057970148,0.058030184,0.058070993,0.058098805,0.058117754,0.058130658,0.058139447,0.058145435,0.058149514,0.058152293,0.058154187,0.058155476,0.058156355,0.058156954},
            {0.02600458,0.030938367,0.034038121,0.036076397,0.037424429,0.038324555,0.038937459,0.039348409,0.039628921,0.039820198,0.039949863,0.040037988,0.040098054,0.040138884,0.04016671,0.040185669,0.04019858,0.040207373,0.040213364,0.040217445,0.040220225,0.04022212,0.04022341,0.040224289,0.040224888},
            {0.013672492,0.018609471,0.021710977,0.023750259,0.025098882,0.025999365,0.026612494,0.027023586,0.027304191,0.027495531,0.027625237,0.027713389,0.027773474,0.027814316,0.027842151,0.027861115,0.02787403,0.027882826,0.027888819,0.027892901,0.027895682,0.027897577,0.027898868,0.027899747,0.027900347}
            };
        private static double[,] bc1TableL34A_epsilon = {
            {5.344924507,5.346298911,5.34742914,5.348297267,5.348928051,5.349374558,5.349690138,5.349906933,5.350057293,5.350160922,5.350231675,5.350279993,5.350313034,5.350335544,5.350350907,5.350361385,5.350368525,5.350373391,5.350376707,5.350378966,5.350380506,5.350381555,5.350382269,5.350382756,5.350383088},
            {4.112036604,4.113075655,4.113950677,4.114631001,4.115128807,4.115482695,4.115733497,4.115906097,4.116025946,4.116108612,4.116165082,4.116203659,4.116230046,4.116248025,4.116260297,4.116268668,4.116274372,4.116278259,4.116280909,4.116282714,4.116283944,4.116284782,4.116285353,4.116285742,4.116286007},
            {3.102501713,3.103279919,3.103953778,3.104484963,3.104876689,3.105156483,3.105355367,3.105492503,3.105587849,3.105653669,3.105698657,3.105729403,3.105750439,3.105764774,3.10577456,3.105781236,3.105785786,3.105788886,3.105790999,3.105792439,3.10579342,3.105794089,3.105794544,3.105794854,3.105795066},
            {2.308086611,2.308661536,2.309177114,2.309590332,2.309897884,2.310118767,2.31027632,2.310385199,2.31046101,2.310513396,2.310549225,2.310573723,2.310590488,2.310601915,2.310609718,2.31061504,2.310618669,2.310621141,2.310622826,2.310623974,2.310624757,2.31062529,2.310625653,2.3106259,2.310626069},
            {1.68892441,1.689333676,1.689719774,1.690036283,1.690274741,1.690447227,1.690570806,1.690656452,1.690716196,1.690757531,1.690785826,1.690805182,1.690818434,1.690827469,1.690833639,1.690837849,1.690840718,1.690842674,1.690844007,1.690844915,1.690845534,1.690845955,1.690846243,1.690846439,1.690846572},
            {1.213120462,1.21338809,1.213663823,1.213898032,1.214077741,1.2142091,1.214303818,1.21436973,1.21441583,1.214447781,1.214469677,1.214484669,1.214494938,1.214501941,1.214506725,1.21450999,1.214512215,1.214513732,1.214514766,1.214515471,1.214515951,1.214516278,1.214516501,1.214516653,1.214516756},
            {0.853364999,0.853505855,0.853683748,0.853845366,0.85397341,0.854068665,0.854138077,0.854186698,0.85422085,0.854244585,0.854260882,0.854272054,0.854279712,0.854284939,0.85428851,0.854290948,0.85429261,0.854293743,0.854294515,0.854295042,0.8542954,0.854295645,0.854295811,0.854295925,0.854296002},
            {0.588091448,0.588115813,0.588205026,0.58830134,0.588383112,0.588446121,0.588492969,0.588526193,0.588549711,0.588566139,0.588577457,0.588585233,0.588590571,0.588594218,0.588596712,0.588598415,0.588599577,0.588600368,0.588600908,0.588601276,0.588601527,0.588601698,0.588601814,0.588601894,0.588601948},
            {0.396071824,0.395987413,0.395995065,0.396031823,0.39607161,0.396105452,0.396131934,0.396151277,0.396165219,0.39617507,0.396181909,0.39618663,0.396189882,0.396192109,0.396193634,0.396194676,0.396195387,0.396195873,0.396196204,0.396196429,0.396196583,0.396196688,0.396196759,0.396196808,0.396196841},
            {0.260924272,0.260739335,0.260672694,0.260655649,0.260657697,0.260665406,0.260673678,0.260680627,0.260686025,0.260690013,0.260692859,0.260694859,0.260696253,0.260697214,0.260697876,0.26069833,0.260698641,0.260698853,0.260698998,0.260699097,0.260699164,0.26069921,0.260699241,0.260699263,0.260699277},
            {0.168164124,0.167888206,0.167755173,0.167690402,0.167659128,0.16764383,0.1676361,0.167632172,0.167630078,0.167628928,0.167628276,0.167627893,0.167627659,0.167627513,0.167627419,0.167627359,0.167627318,0.167627292,0.167627274,0.167627261,0.167627253,0.167627248,0.167627244,0.167627241,0.16762724},
            {0.106057115,0.105701174,0.105510362,0.10540432,0.105344345,0.105309281,0.105287827,0.10527458,0.105266073,0.105260525,0.105256882,0.10525446,0.105252835,0.105251742,0.105251003,0.105250502,0.105250162,0.105249931,0.105249773,0.105249667,0.105249594,0.105249544,0.10524951,0.105249487,0.105249472},
            {0.065478673,0.06505455,0.064814938,0.064674224,0.064590219,0.064538641,0.064505737,0.064484723,0.064470874,0.064461665,0.064455532,0.064451415,0.064448632,0.064446751,0.064445474,0.064444607,0.064444017,0.064443616,0.064443343,0.064443157,0.064443031,0.064442945,0.064442886,0.064442846,0.064442819},
            {0.03961098,0.039130648,0.038851091,0.038682122,0.038578588,0.038513615,0.038471435,0.038444134,0.038425963,0.038413794,0.038405647,0.038400159,0.03839644,0.038393922,0.038392212,0.038391048,0.038390257,0.038389718,0.038389352,0.038389102,0.038388932,0.038388816,0.038388737,0.038388684,0.038388647},
            {0.023463633,0.022938294,0.02262694,0.02243556,0.022316574,0.022241017,0.022191516,0.022159255,0.022137678,0.022123175,0.022113442,0.022106873,0.022102416,0.022099397,0.022097344,0.022095948,0.022094998,0.022094351,0.022093911,0.022093611,0.022093407,0.022093268,0.022093173,0.022093108,0.022093064},
            {0.013587795,0.013027351,0.012691312,0.012482585,0.012351662,0.012267941,0.012212795,0.012176714,0.012152513,0.012136213,0.012125259,0.012117858,0.012112835,0.01210943,0.012107114,0.012105538,0.012104465,0.012103736,0.012103239,0.0121029,0.012102669,0.012102512,0.012102405,0.012102333,0.012102283},
            {0.007685769,0.007098496,0.006743669,0.006521773,0.006381803,0.0062919,0.006232485,0.006193515,0.00616733,0.006149673,0.006137796,0.006129767,0.006124315,0.006120619,0.006118104,0.006116392,0.006115228,0.006114435,0.006113895,0.006113527,0.006113277,0.006113106,0.00611299,0.006112911,0.006112857},
            {0.004277408,0.003670018,0.003301152,0.003069439,0.002922734,0.002828234,0.002765646,0.00272453,0.002696871,0.002678206,0.002665644,0.002657149,0.002651379,0.002647466,0.002644803,0.002642991,0.002641758,0.002640918,0.002640347,0.002639957,0.002639692,0.002639511,0.002639388,0.002639305,0.002639247},
            {0.002396156,0.001773964,0.001394799,0.001155898,0.001004269,0.00090641,0.000841505,0.000798823,0.00077009,0.000750689,0.000737628,0.000728793,0.00072279,0.000718719,0.000715949,0.000714064,0.000712781,0.000711907,0.000711312,0.000710907,0.000710631,0.000710443,0.000710315,0.000710228,0.000710168},
            {0.001411863,0.000778973,0.000392385,0.000148311,-6.85907E-06,-0.00010713,-0.000173698,-0.000217505,-0.000247009,-0.000266938,-0.000280358,-0.000289437,-0.000295606,-0.00029979,-0.000302637,-0.000304575,-0.000305894,-0.000306792,-0.000307404,-0.00030782,-0.000308104,-0.000308297,-0.000308429,-0.000308519,-0.00030858},
            {0.000929727,0.000289217,-0.000102649,-0.000350395,-0.000508076,-0.000610057,-0.000677804,-0.000722407,-0.000752457,-0.000772759,-0.000786433,-0.000795685,-0.000801972,-0.000806236,-0.000809138,-0.000811114,-0.000812458,-0.000813373,-0.000813996,-0.000814421,-0.00081471,-0.000814907,-0.000815041,-0.000815133,-0.000815195},
            {0.000716903,7.1023E-05,-0.000324556,-0.000574884,-0.000734328,-0.000837509,-0.000906084,-0.000951245,-0.000981679,-0.001002243,-0.001016095,-0.001025468,-0.001031838,-0.001036158,-0.001039099,-0.0010411,-0.001042462,-0.00104339,-0.001044021,-0.001044451,-0.001044744,-0.001044944,-0.00104508,-0.001045172,-0.001045236},
            {0.000643282,-6.35736E-06,-0.000404533,-0.000656663,-0.000817338,-0.000921357,-0.000990509,-0.00103606,-0.001066761,-0.001087508,-0.001101484,-0.001110942,-0.001117369,-0.001121729,-0.001124696,-0.001126715,-0.00112809,-0.001129026,-0.001129663,-0.001130097,-0.001130393,-0.001130594,-0.001130731,-0.001130825,-0.001130889},
            {0.000639056,-1.32033E-05,-0.000413186,-0.00066657,-0.000828102,-0.000932704,-0.001002256,-0.001048078,-0.001078965,-0.001099839,-0.001113901,-0.001123418,-0.001129885,-0.001134272,-0.001137258,-0.00113929,-0.001140673,-0.001141615,-0.001142256,-0.001142693,-0.00114299,-0.001143193,-0.001143331,-0.001143425,-0.001143489},
            {0.000667851,1.37701E-05,-0.000387468,-0.000641723,-0.000803848,-0.000908854,-0.000978685,-0.001024695,-0.00105571,-0.001076672,-0.001090795,-0.001100351,-0.001106846,-0.001111252,-0.001114251,-0.001116292,-0.001117681,-0.001118627,-0.001119271,-0.001119709,-0.001120008,-0.001120212,-0.00112035,-0.001120445,-0.001120509}
            };
        // holesize = 9-7/8", 25 x 25 table
        private static double[,] bc2TableH12P_epsilon = {
            {102.2951298,102.2804984,102.2719099,102.2708993,102.2739495,102.2781574,102.2821669,102.2854152,102.2879019,102.2897262,102.2910231,102.2919325,102.2925655,102.2930018,102.293302,102.2935078,102.2936486,102.2937448,102.2938105,102.2938553,102.2938858,102.2939066,102.2939208,102.2939305,102.2939371},
            {84.34507476,84.34870273,84.35167365,84.35710279,84.36351124,84.36945477,84.37438624,84.37812803,84.38089239,84.38287797,84.38427115,84.38524,84.38591066,84.38637131,84.38668748,84.38690392,84.3870518,84.38715273,84.38722162,84.38726858,84.3873006,84.38732243,84.3873373,84.38734743,84.38735434},
            {69.15624873,69.17431002,69.18734653,69.19893057,69.20887946,69.21685333,69.22298639,69.22744412,69.2306537,69.23292202,69.23449709,69.23558499,69.23633465,69.23684803,69.23719965,69.23744004,69.23760413,69.23771606,69.23779241,69.23784445,69.23787993,69.2379041,69.23792058,69.2379318,69.23793945},
            {56.66733642,56.69641228,56.71762957,56.73448582,56.74761588,56.75749553,56.76480147,56.76998195,56.77365347,56.77622157,56.77799266,56.77921041,56.780047,56.78061873,56.78100978,56.78127687,56.78145907,56.78158329,56.78166801,56.78172574,56.78176509,56.7817919,56.78181017,56.78182262,56.7818311},
            {46.35801114,46.39551378,46.42326638,46.4444733,46.46030031,46.47183301,46.48017597,46.48600551,46.49009695,46.49294009,46.49489225,46.49623053,46.49714809,46.4977743,46.49820222,46.49849431,46.49869348,46.49882924,46.4989218,46.49898486,46.49902785,46.49905714,46.49907709,46.49909069,46.49909995},
            {37.82757624,37.87157409,37.90453363,37.92928887,37.94735701,37.96028467,37.96951385,37.97590364,37.98036034,37.9834441,37.98555534,37.98699983,37.98798889,37.98866328,37.98912385,37.98943809,37.9896523,37.98979828,37.9898978,37.9899656,37.99001181,37.99004329,37.99006474,37.99007936,37.99008931},
            {30.74586056,30.7949788,30.83215265,30.85983502,30.87978113,30.89389313,30.90388287,30.91075764,30.9155326,30.91882706,30.92107809,30.92261616,30.92366832,30.92438529,30.92487473,30.92520856,30.92543609,30.92559113,30.92569681,30.9257688,30.92581787,30.9258513,30.92587407,30.92588959,30.92590016},
            {24.8852947,24.93854669,24.97919099,25.00932253,25.03086202,25.04599104,25.05664048,25.06393928,25.06899422,25.07247487,25.07484985,25.07647107,25.07757941,25.07833433,25.07884951,25.07920084,25.07944026,25.07960338,25.07971456,25.0797903,25.07984192,25.07987708,25.07990104,25.07991737,25.07992849},
            {20.01129416,20.06802068,20.11161901,20.14386263,20.1667937,20.18282105,20.1940588,20.20173866,20.20704668,20.21069636,20.21318421,20.21488134,20.21604103,20.21683067,20.21736944,20.21773679,20.2179871,20.21815763,20.21827386,20.21835304,20.21840699,20.21844375,20.2184688,20.21848586,20.21849749},
            {15.97430926,16.0340763,16.08026761,16.11438213,16.13855901,16.15539871,16.16717307,16.17520291,16.18074459,16.18455095,16.18714373,16.18891154,16.19011912,16.19094118,16.19150198,16.1918843,16.19214481,16.19232227,16.19244322,16.19252561,16.19258175,16.19262,16.19264606,16.19266382,16.19267591},
            {12.6380756,12.70061617,12.7491546,12.7849691,12.81028614,12.82787498,12.84014754,12.84850408,12.85426479,12.85821846,12.86091011,12.86274464,12.86399747,12.86485018,12.86543182,12.86582832,12.86609847,12.86628249,12.86640791,12.86649334,12.86655156,12.86659122,12.86661824,12.86663665,12.86664919},
            {9.891958401,9.957101805,10.00780578,10.04518582,10.07155617,10.08984012,10.10257692,10.111239,10.11720509,10.1212972,10.12408189,10.12597927,10.12727476,10.12815638,10.12875768,10.12916756,10.12944681,10.12963702,10.12976666,10.12985497,10.12991514,10.12995614,10.12998407,10.1300031,10.13001606},
            {7.646425068,7.714033722,7.766741935,7.805561191,7.832899047,7.851822306,7.864986828,7.873930855,7.880086756,7.884306919,7.887177745,7.88913335,7.890468367,7.891376785,7.891996311,7.892418595,7.892706282,7.892902244,7.893035797,7.893126766,7.893188754,7.893230985,7.893259756,7.893279359,7.893292713},
            {5.828829617,5.898750105,5.953289533,5.993410277,6.021619439,6.041117569,6.054666548,6.063864011,6.070190545,6.07452585,6.077474136,6.079482101,6.080852671,6.081785194,6.082421117,6.082854559,6.083149839,6.083350968,6.08348804,6.083581406,6.083645027,6.08368837,6.083717899,6.083738017,6.083751724},
            {4.373272172,4.445314172,4.501489656,4.542758466,4.5717311,4.59173108,4.60561494,4.615032864,4.6215077,4.625943023,4.62895857,4.631011989,4.63241342,4.633366862,4.634017016,4.63446014,4.634762008,4.634967621,4.635107748,4.635203193,4.63526823,4.635312538,4.635342725,4.635363291,4.635377303},
            {3.22363212,3.297561143,3.355153942,3.397403166,3.427022165,3.447444677,3.461609457,3.471211855,3.477810577,3.482329353,3.485400977,3.487492272,3.488919409,3.489890271,3.490552273,3.491003458,3.49131081,3.491520155,3.491662824,3.491760001,3.491826217,3.491871328,3.491902062,3.491923001,3.491937266},
            {2.328363793,2.403914065,2.462693777,2.505751433,2.535897973,2.556662912,2.571054226,2.580804864,2.587502895,2.592088455,2.595204901,2.597326446,2.5987741,2.599758863,2.600430316,2.600887929,2.601199655,2.601411976,2.601556672,2.601655229,2.601722385,2.601768137,2.601799306,2.601820542,2.60183501},
            {1.641748368,1.718641744,1.778380823,1.822081383,1.852642618,1.873674484,1.888241305,1.898106284,1.904880673,1.909517468,1.912668248,1.914812939,1.916276281,1.917271667,1.91795034,1.918412863,1.918727928,1.918942522,1.919088766,1.919188376,1.91925625,1.919302491,1.919333994,1.919355457,1.919370079},
            {1.123015087,1.200985377,1.261475872,1.30567167,1.336548376,1.35778139,1.372479532,1.38242962,1.389260633,1.39393532,1.397111443,1.399273198,1.400748095,1.4017513,1.402435285,1.40290142,1.403218941,1.403435206,1.403582588,1.403682972,1.403751374,1.403797974,1.403829722,1.403851351,1.403866087},
            {0.735910834,0.814722919,0.8757875,0.920355173,0.951465552,0.972845975,0.987639566,0.997651133,1.004522865,1.009224712,1.01241896,1.014592898,1.016076036,1.017084813,1.017772582,1.018241289,1.018560559,1.018778013,1.018926204,1.01902714,1.019095917,1.019142773,1.019174694,1.019196443,1.01921126},
            {0.449378771,0.528833582,0.590325929,0.635165266,0.666443558,0.687928494,0.702789043,0.712843388,0.719743282,0.724463832,0.727670521,0.729852804,0.731341578,0.732354162,0.733044514,0.733514975,0.733835437,0.734053703,0.734202446,0.734303758,0.734372791,0.734419821,0.734451861,0.73447369,0.734488562},
            {0.23899402,0.318924501,0.380724562,0.425754504,0.45714803,0.47870335,0.493608298,0.503690665,0.510608839,0.515341445,0.518556116,0.520743734,0.522236102,0.52325111,0.523943104,0.524414681,0.5247359,0.52495468,0.525103774,0.525205324,0.52527452,0.52532166,0.525353776,0.525375657,0.525390564},
            {0.086339826,0.166608722,0.228620337,0.273777097,0.305244945,0.326844404,0.341776531,0.351875716,0.358804692,0.363544342,0.366763636,0.368954325,0.370448754,0.371465146,0.372158078,0.372630289,0.37295194,0.373171013,0.373320306,0.373421992,0.373491279,0.373538483,0.373570641,0.373592551,0.373607478},
            {-0.02281351,0.057686482,0.119836636,0.165072873,0.196585233,0.218209981,0.233157054,0.243265165,0.250199711,0.25494291,0.258164494,0.260356685,0.261852113,0.262869173,0.263562554,0.264035068,0.264356925,0.264576137,0.264725525,0.264827275,0.264896606,0.26494384,0.264976018,0.264997942,0.265012878},
            {-0.099803294,-0.019151293,0.043085269,0.088368084,0.119904714,0.141542194,0.156496193,0.166608116,0.173544869,0.178289387,0.181511778,0.183704477,0.185200233,0.186217507,0.18691103,0.187383639,0.187705559,0.187924814,0.188074231,0.188176001,0.188245346,0.188292588,0.188324774,0.188346701,0.18836164}
            };
        private static double[,] bc2TableH12A_epsilon = {
            {13.7122237,13.71573531,13.72064815,13.72526915,13.72890279,13.73154658,13.73342761,13.73471832,13.73561042,13.73622303,13.73664,13.73692408,13.73711801,13.73724996,13.73733993,13.73740126,13.73744304,13.7374715,13.73749089,13.7375041,13.7375131,13.73751923,13.73752341,13.73752626,13.7375282},
            {11.05530249,11.05875535,11.06280083,11.06647536,11.06933932,11.07141817,11.07289642,11.07391072,11.07461184,11.07509335,11.07542112,11.07564445,11.07579691,11.07590064,11.07597139,11.0760196,11.07605245,11.07607483,11.07609007,11.07610046,11.07610754,11.07611236,11.07611564,11.07611788,11.07611941},
            {8.821933313,8.825735421,8.829362061,8.832438482,8.834770432,8.836440237,8.837618557,8.838423277,8.838977856,8.83935797,8.839616379,8.839792285,8.839912299,8.839993926,8.840049576,8.840087499,8.840113331,8.840130924,8.840142914,8.84015108,8.840156644,8.840160435,8.840163017,8.840164777,8.840165975},
            {7.001719731,7.005999719,7.009450191,7.012150908,7.014117856,7.015495518,7.016454708,7.017104147,7.017549175,7.017853035,7.018059069,7.018199076,7.018294484,7.018359322,7.018403502,7.018433597,7.018454091,7.018468047,7.018477556,7.018484033,7.018488445,7.018491451,7.018493499,7.018494895,7.018495845},
            {5.516933142,5.521703278,5.525102771,5.527563399,5.529275469,5.530441817,5.531239531,5.531773274,5.532136114,5.532382509,5.532548957,5.532661777,5.532738525,5.53279062,5.532826089,5.532850237,5.532866674,5.532877865,5.532885489,5.532890681,5.532894218,5.532896627,5.532898269,5.532899387,5.532900149},
            {4.307716865,4.312956574,4.316379079,4.318691727,4.3202281,4.321243182,4.321923156,4.322371655,4.322673555,4.322877168,4.323014067,4.323106558,4.323169337,4.323211886,4.323240825,4.323260513,4.323273908,4.323283025,4.323289234,4.323293462,4.323296342,4.323298304,4.32329964,4.323300551,4.323301171},
            {3.324703228,3.330385365,3.333877455,3.336106579,3.337524804,3.338433161,3.339028244,3.339414554,3.339671687,3.339843734,3.339958769,3.340036191,3.340088603,3.34012406,3.340148146,3.340164518,3.340175651,3.340183225,3.340188382,3.340191893,3.340194285,3.340195913,3.340197023,3.340197778,3.340198293},
            {2.533304848,2.539398911,2.54298878,2.545179368,2.546521248,2.547355863,2.547890646,2.548232144,2.548456749,2.548605743,2.548704759,2.548771117,2.548815905,2.548846144,2.548866655,2.548880584,2.54889005,2.548896487,2.548900868,2.54890385,2.548905881,2.548907264,2.548908206,2.548908848,2.548909285},
            {1.898174379,1.904653159,1.908357539,1.910540187,1.911835076,1.912619437,1.913111566,1.913420776,1.913621701,1.913753807,1.91384104,1.913899238,1.913938396,1.913964775,1.913982641,1.913994762,1.914002992,1.914008586,1.914012393,1.914014983,1.914016747,1.914017948,1.914018766,1.914019323,1.914019703},
            {1.395324908,1.402158942,1.405983677,1.40817697,1.409444172,1.410194199,1.410655813,1.410941424,1.411124837,1.411244366,1.411322785,1.411374862,1.411409788,1.411433262,1.411449136,1.411459894,1.411467194,1.411472152,1.411475526,1.41147782,1.411479383,1.411480446,1.411481171,1.411481664,1.411482},
            {1.002298767,1.009453588,1.013393714,1.01560513,1.016854842,1.017579649,1.018017958,1.018285229,1.018454906,1.018564515,1.018635958,1.018683179,1.018714742,1.018735907,1.018750197,1.018759869,1.018766427,1.01877088,1.018773908,1.018775967,1.018777369,1.018778323,1.018778973,1.018779416,1.018779717},
            {0.699880604,0.707314497,0.711355024,0.71358261,0.714817557,0.71552077,0.715939039,0.716190507,0.71634833,0.716449369,0.716514783,0.716557805,0.71658646,0.716605627,0.716618545,0.716627278,0.716633195,0.71663721,0.716639939,0.716641794,0.716643057,0.716643917,0.716644502,0.716644901,0.716645172},
            {0.471569902,0.479234245,0.483352428,0.485587359,0.486804957,0.487486362,0.487885127,0.488121449,0.488268001,0.488360928,0.488420649,0.488459714,0.488485632,0.488502919,0.488514547,0.488522398,0.488527712,0.488531315,0.488533763,0.488535427,0.48853656,0.48853733,0.488537855,0.488538212,0.488538456},
            {0.303155492,0.310997485,0.315166315,0.31739606,0.318590898,0.319248244,0.319626602,0.319847453,0.319982638,0.320067446,0.320121497,0.320156632,0.320179835,0.320195262,0.320205614,0.320212592,0.32021731,0.320220507,0.320222677,0.320224152,0.320225156,0.320225839,0.320226304,0.32022662,0.320226836},
            {0.18189495,0.189862408,0.194054739,0.196266259,0.197432387,0.198062985,0.198419704,0.198624528,0.19874809,0.198824661,0.198872987,0.198904166,0.198924644,0.198938204,0.198947278,0.198953382,0.198957503,0.198960293,0.198962186,0.198963472,0.198964347,0.198964942,0.198965347,0.198965622,0.19896581},
            {0.097010251,0.105055866,0.109247868,0.111430201,0.112562948,0.113164921,0.113499301,0.113687891,0.113799809,0.113868184,0.113910837,0.113938109,0.113955898,0.113967619,0.113975435,0.11398068,0.113984214,0.113986604,0.113988225,0.113989325,0.113990073,0.113990581,0.113990927,0.113991163,0.113991324},
            {0.039365507,0.047450275,0.051623744,0.053769534,0.054866504,0.055439425,0.055751722,0.055924498,0.05602517,0.056085672,0.056122896,0.056146435,0.056161661,0.056171632,0.05617825,0.056182677,0.056185654,0.056187663,0.056189025,0.056189948,0.056190575,0.056191002,0.056191292,0.056191489,0.056191624},
            {0.001552699,0.009647699,0.01379106,0.015897127,0.016958517,0.017503595,0.017795131,0.017953201,0.018043487,0.018096749,0.018128993,0.018149117,0.018162,0.01817037,0.018175895,0.018179576,0.018182044,0.018183706,0.018184831,0.018185593,0.01818611,0.018186462,0.018186701,0.018186864,0.018186975},
            {-0.022346191,-0.014259753,-0.010151818,-0.008084918,-0.007056702,-0.006536921,-0.006263985,-0.006118978,-0.006037872,-0.005990987,-0.005963119,-0.005945994,-0.005935166,-0.005928197,-0.00592363,-0.005920603,-0.00591858,-0.005917221,-0.005916304,-0.005915683,-0.005915261,-0.005914975,-0.005914781,-0.005914648,-0.005914558},
            {-0.036829365,-0.028762269,-0.024690622,-0.022659961,-0.021661272,-0.021163579,-0.020906705,-0.020772908,-0.020699644,-0.020658194,-0.020634049,-0.020619471,-0.020610387,-0.020604608,-0.020600853,-0.02059838,-0.020596735,-0.020595633,-0.020594891,-0.02059439,-0.02059405,-0.020593819,-0.020593663,-0.020593556,-0.020593483},
            {-0.045009228,-0.036967062,-0.032930109,-0.030931732,-0.029958563,-0.029479658,-0.029236322,-0.029111916,-0.029045202,-0.029008278,-0.028987228,-0.028974766,-0.02896713,-0.028962337,-0.028959256,-0.028957242,-0.028955911,-0.028955023,-0.028954426,-0.028954024,-0.028953751,-0.028953567,-0.028953441,-0.028953356,-0.028953298},
            {-0.04893353,-0.040918355,-0.036913026,-0.034942516,-0.03399081,-0.033527484,-0.033295278,-0.033178552,-0.033117174,-0.033083929,-0.033065392,-0.033054646,-0.033048184,-0.03304419,-0.033041654,-0.033040013,-0.033038935,-0.03303822,-0.033037741,-0.033037418,-0.033037201,-0.033037053,-0.033036953,-0.033036885,-0.033036839},
            {-0.050048635,-0.042059701,-0.038081828,-0.036134476,-0.035200215,-0.034749389,-0.034526041,-0.034415398,-0.034358231,-0.034327884,-0.034311323,-0.034301925,-0.034296384,-0.034293018,-0.03429091,-0.03428956,-0.034288681,-0.034288101,-0.034287714,-0.034287455,-0.03428728,-0.034287162,-0.034287082,-0.034287027,-0.03428699},
            {-0.049445735,-0.041480307,-0.037525147,-0.035596289,-0.034675691,-0.03423454,-0.034018001,-0.033912009,-0.033858052,-0.03382991,-0.03381485,-0.033806475,-0.033801632,-0.033798741,-0.033796958,-0.033795829,-0.0337951,-0.033794623,-0.033794306,-0.033794095,-0.033793952,-0.033793856,-0.033793791,-0.033793747,-0.033793717},
            {-0.047912684,-0.039967107,-0.036030015,-0.03411544,-0.033205214,-0.032771331,-0.03255987,-0.032457331,-0.032405751,-0.032379237,-0.032365284,-0.032357663,-0.032353334,-0.032350794,-0.032349249,-0.032348282,-0.032347665,-0.032347263,-0.032346997,-0.032346821,-0.032346702,-0.032346622,-0.032346568,-0.032346532,-0.032346507}
            };
        private static double[,] bc2TableH34P_epsilon = {
            {101.6622314,101.501291,101.3762843,101.295287,101.2471997,101.2192363,101.2026455,101.1927999,101.1867199,101.1828876,101.1804392,101.1788457,101.1777926,101.1770922,101.1766222,101.1763053,101.176091,101.1759458,101.1758472,101.1757802,101.1757347,101.1757037,101.1756825,101.1756682,101.1756584},
            {83.55011571,83.44371352,83.35210167,83.28987759,83.25187668,83.22934133,83.2157702,83.20762114,83.20254181,83.19931702,83.19724539,83.19589155,83.19499427,83.19439627,83.19399431,83.19372306,83.19353953,83.19341511,83.19333059,83.19327314,83.19323406,83.19320746,83.19318935,83.19317702,83.19316862},
            {68.18657429,68.12454789,68.06244033,68.01815118,67.99059733,67.97417137,67.96429205,67.9583855,67.95472356,67.95241075,67.95093166,67.94996852,67.94933193,67.94890852,67.94862433,67.94843274,67.9483032,67.94821543,67.94815583,67.94811532,67.94808777,67.94806902,67.94805626,67.94804757,67.94804165},
            {55.52542854,55.4984606,55.46101207,55.43243366,55.41443093,55.40381129,55.39756281,55.39392634,55.39173277,55.39038183,55.38953613,55.3889947,55.38864144,55.38840871,55.38825357,55.38814949,55.38807936,55.38803196,55.38799981,55.387978,55.38796317,55.38795308,55.38794622,55.38794155,55.38793837},
            {45.05416598,45.05529143,45.03837366,45.02327259,45.01367458,45.00827679,45.00535369,45.00382707,45.00301379,45.00257479,45.00233333,45.002196,45.00211509,45.00206606,45.00203544,45.00201588,45.00200317,45.0019948,45.00198922,45.00198549,45.00198297,45.00198127,45.00198011,45.00197933,45.0019788},
            {36.37828151,36.40229554,36.40252747,36.39890374,36.39657972,36.39576273,36.39578928,36.39615058,36.39658064,36.39696716,36.39727466,36.39750539,36.39767299,36.39779178,36.39787501,36.39793278,36.39797262,36.39799998,36.39801873,36.39803155,36.39804031,36.39804629,36.39805037,36.39805315,36.39805505},
            {29.17495657,29.21797838,29.23266056,29.23882602,29.2427719,29.24593889,29.24854975,29.25057479,29.25210541,29.25322503,29.25402118,29.25458009,29.25496953,29.25523824,29.25542324,29.25555016,29.255637,29.25569633,29.25573685,29.25576449,29.25578334,29.25579619,29.25580495,29.25581092,29.25581499},
            {23.22618106,23.28519704,23.31210952,23.32661732,23.33594262,23.34254863,23.34740179,23.35087634,23.35336879,23.35513062,23.35635555,23.35720277,23.35778726,23.35818787,23.35846244,23.35865023,23.35877846,23.35886595,23.35892564,23.35896633,23.35899407,23.35901297,23.35902585,23.35903463,23.35904061},
            {18.30508544,18.37782246,18.41521078,18.43688226,18.45084446,18.46042638,18.46722667,18.47196355,18.4752955,18.47761878,18.47921903,18.48031883,18.48107429,18.48159057,18.48194372,18.48218492,18.48234947,18.48246167,18.48253818,18.48259032,18.48262586,18.48265008,18.48266658,18.48267782,18.48268548},
            {14.26810257,14.35268298,14.39904492,14.42684566,14.44477998,14.45691627,14.46539133,14.4712159,14.47527226,14.47808054,14.48000526,14.48132354,14.48222697,14.48284337,14.48326454,14.483552,14.483748,14.48388159,14.48397268,14.48403474,14.48407703,14.48410585,14.48412549,14.48413887,14.48414798},
            {10.98090495,11.0757292,11.12975786,11.16277255,11.18408194,11.19838903,11.20828832,11.21503858,11.21971183,11.22293336,11.22513467,11.22663924,11.22766885,11.22837066,11.22884986,11.22917676,11.2293996,11.22955145,11.22965497,11.22972549,11.22977355,11.2298063,11.22982861,11.22984381,11.22985416},
            {8.329972218,8.433603377,8.494121092,8.531517966,8.555654528,8.571777185,8.58286678,8.590390436,8.59557906,8.599145808,8.601578167,8.603238362,8.604373386,8.605146541,8.605674218,8.606034084,8.606279338,8.606446437,8.606560339,8.606637933,8.60669081,8.606726836,8.606751382,8.606768105,8.606779499},
            {6.21786494,6.328961394,6.394882648,6.435895054,6.462351725,6.479959447,6.492020648,6.500174752,6.505783104,6.509630842,6.512251188,6.514037966,6.515258718,6.516089888,6.516656981,6.517043645,6.517307123,6.517486622,6.517608967,6.517692308,6.517749101,6.517787794,6.517814156,6.517832117,6.517844353},
            {4.559898379,4.677188959,4.747509019,4.791432267,4.819743448,4.838532417,4.851363813,4.860016475,4.865956193,4.870025505,4.872793967,4.874680427,4.87596866,4.876845485,4.877443591,4.877851339,4.878129153,4.878318405,4.878447391,4.878535254,4.878595126,4.878635916,4.878663707,4.878682641,4.878695541},
            {3.276575274,3.398886202,3.472701825,3.518909234,3.548662778,3.568364554,3.581788295,3.590823068,3.597016129,3.601254546,3.60413591,3.606098287,3.607437885,3.608349445,3.608971142,3.609394922,3.609683638,3.609880305,3.610014341,3.61010564,3.610167853,3.610210238,3.610239115,3.610258789,3.610272193},
            {2.298597734,2.424872048,2.501392372,2.549342682,2.58018529,2.600570771,2.614435486,2.623753429,2.630133611,2.634496632,2.637461048,2.639479205,2.640856511,2.641793558,2.642432557,2.642868093,2.643164801,2.643366903,2.64350464,2.643598459,2.643662388,2.643705941,2.643735614,2.64375583,2.643769603},
            {1.563916394,1.693241364,1.771801527,1.821046419,1.852688172,1.87357051,1.887753262,1.89727425,1.903788035,1.908239747,1.911263146,1.913320856,1.914724871,1.915679959,1.916331197,1.916775047,1.917077405,1.91728335,1.917423703,1.917519302,1.917584443,1.917628823,1.917659058,1.917679657,1.917693691},
            {1.019633933,1.151249969,1.231310694,1.281492254,1.313704201,1.334936979,1.349341968,1.359003818,1.365609787,1.37012245,1.373186268,1.375271028,1.376693285,1.37766068,1.378320263,1.378769779,1.379075986,1.379284548,1.379426683,1.379523494,1.379589461,1.379634403,1.379665021,1.379685881,1.379700093},
            {0.621452642,0.754752625,0.835893448,0.886737298,0.919346117,0.94081954,0.955375438,0.96513209,0.971799682,0.976352885,0.979443488,0.981546127,0.982980418,0.983955923,0.984621001,0.985074244,0.985382983,0.985593267,0.985736572,0.98583418,0.98590069,0.985946001,0.985976871,0.985997902,0.986012231},
            {0.333082614,0.467599822,0.549504893,0.600808419,0.633687841,0.655322764,0.669978577,0.679797309,0.68650491,0.691084263,0.694192063,0.696306142,0.697748116,0.698728789,0.699397363,0.699852978,0.700163327,0.700374703,0.700518753,0.700616867,0.700683722,0.700729268,0.700760297,0.700781437,0.70079584},
            {0.125627926,0.261012438,0.343449481,0.395065895,0.42812555,0.44986589,0.464585765,0.474443705,0.481176275,0.4857718,0.488890161,0.491011233,0.492457885,0.493441698,0.494112394,0.494569445,0.494880768,0.495092806,0.495237305,0.495335726,0.495402789,0.495448476,0.495479602,0.495500809,0.495515256},
            {-0.022733301,0.113257536,0.196056131,0.247879111,0.281054241,0.302860161,0.317618808,0.327499914,0.334246947,0.338851692,0.341976005,0.344100981,0.34555023,0.346535779,0.347207643,0.347665484,0.347977341,0.348189742,0.348334488,0.348433076,0.348500253,0.348546018,0.348577197,0.348598439,0.348612911},
            {-0.127993467,0.008410329,0.091446411,0.143399683,0.17664442,0.198488005,0.213267862,0.223161072,0.229915361,0.234524578,0.237651701,0.239778484,0.241228916,0.242215247,0.242887634,0.243345826,0.243657921,0.243870482,0.244015337,0.244113999,0.244181226,0.244227025,0.244258228,0.244279486,0.244293968},
            {-0.201949429,-0.065272712,0.017912975,0.069943579,0.103226657,0.12508919,0.139878645,0.149776726,0.156533601,0.161144234,0.164272154,0.166399404,0.16785012,0.168836627,0.169509127,0.169967393,0.170279535,0.170492129,0.170637005,0.170735681,0.170802918,0.170848725,0.170879931,0.170901192,0.170915677},
            {-0.253435759,-0.116584225,-0.033308875,0.01876388,0.052065061,0.073934718,0.088726591,0.098625152,0.105381818,0.109992056,0.113119593,0.115246528,0.116697004,0.117683336,0.118355712,0.11881389,0.119125972,0.119338524,0.119483371,0.119582028,0.119649251,0.119695048,0.119726249,0.119747506,0.119761988}
            };
        private static double[,] bc2TableH34A_epsilon = {
            {12.79848833,12.79458464,12.80135818,12.81107597,12.81999383,12.82703958,12.8323142,12.83605605,12.83870036,12.84054384,12.84181157,12.8426813,12.84327784,12.84368504,12.84396333,12.8441533,12.84428284,12.84437114,12.84443134,12.84447236,12.84450032,12.84451937,12.84453235,12.84454119,12.84454722},
            {10.18470402,10.17959587,10.18337613,10.1901245,10.19667999,10.20199678,10.20603549,10.20892597,10.21098005,10.21241727,10.213408,10.21408878,10.21455623,10.21487554,10.21509388,10.21524297,10.21534466,10.21541398,10.21546126,10.21549347,10.21551542,10.21553038,10.21554058,10.21554752,10.21555225},
            {7.998857582,7.994036329,7.996230238,8.001078719,8.006012295,8.010097552,8.013236344,8.015498184,8.017112435,8.018245061,8.019027262,8.019565415,8.019935228,8.020187989,8.020360883,8.02047897,8.02055953,8.020614455,8.020651911,8.020677435,8.020694833,8.020706688,8.020714766,8.02072027,8.02072402},
            {6.2301748,6.226312535,6.227750325,6.231402385,6.235233081,6.238450445,6.240942176,6.242746424,6.244038012,6.244946039,6.245573949,6.246006324,6.246303621,6.246506897,6.24664598,6.246740992,6.246805816,6.246850017,6.246880162,6.246900705,6.246914707,6.246924249,6.246930751,6.246935181,6.246938199},
            {4.80145881,4.798788757,4.799915736,4.80279379,4.805851315,4.808439692,4.810454154,4.811917356,4.812966902,4.813705741,4.814217104,4.814569432,4.814811785,4.814977537,4.815090966,4.815168462,4.81522134,4.815257398,4.81528199,4.815298749,4.815310173,4.815317957,4.815323262,4.815326876,4.815329338},
            {3.653052168,3.651592827,3.652641194,3.655002498,3.657500921,3.659620907,3.661274679,3.662477954,3.663342075,3.663950872,3.664372461,3.664663041,3.66486297,3.66499973,3.66509333,3.665157284,3.665200924,3.665230683,3.66525098,3.665264812,3.665274241,3.665280666,3.665285044,3.665288027,3.66529006},
            {2.735662404,2.735332828,2.736415656,2.738417891,2.740498356,2.742259668,2.743634029,2.744634645,2.745353631,2.745860391,2.746211425,2.746453426,2.746619955,2.74673388,2.746811856,2.746865137,2.746901496,2.74692629,2.746943201,2.746954726,2.746962582,2.746967935,2.746971583,2.746974069,2.746975762},
            {2.013697149,2.014362987,2.015522419,2.017261534,2.019018844,2.020498313,2.021651457,2.022490955,2.023094269,2.023519578,2.023814235,2.024017393,2.024157204,2.024252856,2.024318328,2.024363066,2.024393595,2.024414415,2.024428615,2.024438292,2.024444889,2.024449384,2.024452447,2.024454534,2.024455956},
            {1.450686416,1.452193763,1.453427973,1.454956403,1.456450548,1.457699358,1.458671036,1.459378195,1.459886421,1.460244739,1.460493012,1.460664204,1.460782025,1.460862635,1.460917814,1.460955519,1.46098125,1.460998796,1.461010765,1.461018921,1.461024481,1.46102827,1.461030851,1.46103261,1.461033809},
            {1.02041867,1.022600252,1.023879795,1.025222661,1.026491682,1.027544784,1.028363044,1.028958524,1.029386593,1.029688474,1.029897686,1.030041966,1.030141276,1.030209227,1.030255742,1.030287528,1.03030922,1.030324013,1.030334103,1.03034098,1.030345667,1.030348862,1.030351038,1.030352521,1.030353532},
            {0.698029094,0.700717736,0.701998469,0.703163566,0.704230608,0.705111549,0.705796048,0.706294625,0.706653332,0.706906461,0.707081967,0.707203042,0.707286397,0.70734344,0.707382492,0.707409181,0.707427395,0.707439817,0.707448289,0.707454063,0.707458,0.707460682,0.70746251,0.707463755,0.707464604},
            {0.461806576,0.464844824,0.466078551,0.467065274,0.467945237,0.468670887,0.469236228,0.469649062,0.469946644,0.470156916,0.47030284,0.470403568,0.470472945,0.470520435,0.470552954,0.47057518,0.47059035,0.470600697,0.470607754,0.470612564,0.470615843,0.470618077,0.4706196,0.470620637,0.470621344},
            {0.293010337,0.296259334,0.297402635,0.2982092,0.298914077,0.299498407,0.299956789,0.300293249,0.300536631,0.300709012,0.300828829,0.300911625,0.30096869,0.301007772,0.301034542,0.301052843,0.301065336,0.301073857,0.30107967,0.301083632,0.301086333,0.301088173,0.301089427,0.301090282,0.301090864},
            {0.175761096,0.179107562,0.180128221,0.180756797,0.181299431,0.181756164,0.182119248,0.182388174,0.182583851,0.182722978,0.182819928,0.182887033,0.182933337,0.182965073,0.182986822,0.183001696,0.183011851,0.183018779,0.183023506,0.183026728,0.183028924,0.183030421,0.183031441,0.183032136,0.18303261},
            {0.096603402,0.099963386,0.100843147,0.101301851,0.101697317,0.102040872,0.102320427,0.10253057,0.102684899,0.102795283,0.102872501,0.102926086,0.102963122,0.102988535,0.103005964,0.10301789,0.103026035,0.103031594,0.103035386,0.103037972,0.103039734,0.103040936,0.103041754,0.103042312,0.103042692},
            {0.0448501,0.048168117,0.04890252,0.049205584,0.049471448,0.049717173,0.049925262,0.050085417,0.050204717,0.05029081,0.050351381,0.050393569,0.050422801,0.050442891,0.050456684,0.05046613,0.050472584,0.05047699,0.050479997,0.050482047,0.050483445,0.050484398,0.050485047,0.05048549,0.050485791},
            {0.012178816,0.015423772,0.016019379,0.01618538,0.016340583,0.01650405,0.016652568,0.016771274,0.016861625,0.016927687,0.016974548,0.01700736,0.017030174,0.01704589,0.017056697,0.017064104,0.01706917,0.017072629,0.017074991,0.017076602,0.0170777,0.017078449,0.017078959,0.017079307,0.017079544},
            {-0.00758637,-0.004426893,-0.003956035,-0.003906297,-0.003842697,-0.003746466,-0.003646282,-0.003561056,-0.00349402,-0.003444061,-0.003408208,-0.003382917,-0.003365248,-0.003353039,-0.003344625,-0.00333885,-0.003334897,-0.003332196,-0.00333035,-0.003329092,-0.003328233,-0.003327648,-0.003327249,-0.003326977,-0.003326792},
            {-0.018918841,-0.015844452,-0.015480371,-0.015525972,-0.015536044,-0.015493324,-0.015431371,-0.015372522,-0.015323811,-0.015286488,-0.015259261,-0.015239862,-0.015226221,-0.015216756,-0.015210215,-0.015205717,-0.015202634,-0.015200525,-0.015199084,-0.015198101,-0.01519743,-0.015196973,-0.015196661,-0.015196448,-0.015196303},
            {-0.024931041,-0.021934204,-0.021658267,-0.021780011,-0.021847991,-0.021846962,-0.021814636,-0.021776161,-0.021741572,-0.021713974,-0.021693381,-0.021678508,-0.021667961,-0.021660602,-0.021655498,-0.02165198,-0.021649565,-0.021647912,-0.021646781,-0.021646009,-0.021645482,-0.021645123,-0.021644878,-0.021644711,-0.021644597},
            {-0.027640052,-0.024710647,-0.024505897,-0.024687453,-0.024800291,-0.024831299,-0.024821628,-0.024798684,-0.024774839,-0.024754628,-0.02473907,-0.02472763,-0.024719429,-0.024713667,-0.024709653,-0.024706878,-0.024704969,-0.02470366,-0.024702764,-0.024702152,-0.024701735,-0.02470145,-0.024701255,-0.024701123,-0.024701032},
            {-0.028293964,-0.025421595,-0.025273496,-0.025501462,-0.025648641,-0.025703985,-0.02571144,-0.025700198,-0.025684431,-0.025669767,-0.025657986,-0.025649121,-0.025642678,-0.025638112,-0.025634914,-0.025632695,-0.025631165,-0.025630115,-0.025629395,-0.025628903,-0.025628566,-0.025628337,-0.02562818,-0.025628074,-0.025628001},
            {-0.02770346,-0.024878149,-0.024774402,-0.025037847,-0.025210937,-0.025284495,-0.025304703,-0.025302146,-0.025292362,-0.025281799,-0.025272808,-0.025265843,-0.025260697,-0.025257014,-0.025254418,-0.025252609,-0.025251358,-0.025250498,-0.025249908,-0.025249504,-0.025249228,-0.02524904,-0.025248911,-0.025248823,-0.025248764},
            {-0.026428746,-0.023641277,-0.02357161,-0.023861714,-0.024054018,-0.024140976,-0.024170514,-0.02417429,-0.024168858,-0.024161274,-0.024154307,-0.02414872,-0.024144513,-0.024141469,-0.024139309,-0.024137797,-0.024136749,-0.024136026,-0.02413553,-0.02413519,-0.024134958,-0.024134799,-0.024134691,-0.024134617,-0.024134567},
            {-0.024846738,-0.022089053,-0.022045151,-0.022354983,-0.022561324,-0.022657987,-0.022694247,-0.022702568,-0.022700251,-0.022694797,-0.022689274,-0.022684669,-0.022681133,-0.022678545,-0.022676695,-0.022675394,-0.02267449,-0.022673866,-0.022673437,-0.022673142,-0.022672941,-0.022672803,-0.022672709,-0.022672645,-0.022672601}
            };
        private static double[,] bc2TableL12P_epsilon = {
            {50.04471349,50.04909136,50.05248391,50.05505156,50.05691487,50.05823706,50.05917435,50.05981992,50.06026856,50.06057822,50.06078987,50.06093451,50.06103347,50.06110091,50.06114695,50.06117836,50.06119976,50.06121435,50.06122429,50.06123106,50.06123568,50.06123883,50.06124097,50.06124243,50.06124342},
            {41.00129438,41.00785938,41.01263554,41.01610008,41.01854473,41.02024782,41.02144046,41.02225522,41.02281835,41.0232056,41.0234696,41.02364973,41.02377282,41.02385664,41.02391383,41.02395283,41.02397941,41.02399751,41.02400985,41.02401826,41.02402399,41.02402789,41.02403055,41.02403236,41.02403359},
            {33.32762519,33.33607063,33.34204831,33.34629774,33.34925412,33.35129392,33.352713,33.35367812,33.35434315,33.35479952,33.35511023,33.355322,33.35546663,33.35556507,33.35563222,33.355678,33.35570919,33.35573044,33.35574492,33.35575478,33.35576151,33.35576609,33.35576921,33.35577133,33.35577278},
            {26.99978553,27.00981345,27.01681116,27.02173151,27.0251276,27.02745783,27.02907276,27.03016818,27.03092164,27.03143806,27.03178935,27.03202864,27.03219201,27.03230317,27.03237899,27.03243067,27.03246587,27.03248986,27.0325062,27.03251733,27.03252492,27.03253009,27.03253361,27.03253601,27.03253764},
            {21.76491234,21.776305,21.78418964,21.78969715,21.79347996,21.79606656,21.79785482,21.79906578,21.79989776,21.80046754,21.80085491,21.8011187,21.80129873,21.80142122,21.80150475,21.80156168,21.80160046,21.80162688,21.80164488,21.80165715,21.8016655,21.8016712,21.80167508,21.80167772,21.80167952},
            {17.43063789,17.44323684,17.451911,17.45794418,17.46207474,17.46489263,17.46683763,17.46815324,17.46905642,17.46967463,17.47009477,17.4703808,17.47057598,17.47070876,17.4707993,17.47086101,17.47090304,17.47093167,17.47095118,17.47096447,17.47097353,17.4709797,17.4709839,17.47098677,17.47098872},
            {13.84069603,13.85438228,13.8637719,13.87028354,13.87473173,13.87776141,13.8798502,13.88126195,13.88223059,13.88289336,13.88334367,13.88365018,13.88385932,13.88400157,13.88409857,13.88416467,13.8842097,13.88424037,13.88426127,13.88427551,13.88428521,13.88429182,13.88429632,13.88429939,13.88430148},
            {10.89068475,10.90535455,10.91539345,10.92234055,10.92707846,10.93030166,10.93252201,10.93402179,10.93505042,10.93575404,10.936232,10.9365573,10.93677923,10.93693018,10.9370331,10.93710324,10.93715102,10.93718356,10.93720574,10.93722085,10.93723114,10.93723815,10.93724293,10.93724618,10.9372484},
            {8.470475321,8.486035261,8.496662359,8.504004421,8.509005399,8.512404466,8.514744444,8.516324314,8.517407532,8.518148331,8.518651482,8.518993879,8.519227463,8.519386335,8.51949465,8.519568465,8.519618746,8.519652992,8.51967633,8.519692226,8.519703058,8.519710437,8.519715464,8.519718889,8.519721223},
            {6.508999736,6.525350075,6.536498942,6.544191232,6.549425463,6.552980465,6.555426523,6.557077415,6.558209045,6.558982818,6.559508303,6.559865869,6.560109788,6.560275682,6.560388783,6.560465858,6.560518358,6.560554116,6.560578484,6.560595081,6.560606391,6.560614095,6.560619345,6.560622921,6.560625357},
            {4.937165054,4.954199719,4.965799079,4.97379324,4.9792283,4.982917469,4.985454754,4.987166705,4.988339948,4.989142059,4.989686736,4.990057337,4.990310137,4.990482065,4.990599277,4.990679153,4.990733561,4.990770617,4.99079587,4.99081307,4.99082479,4.990832775,4.990838214,4.99084192,4.990844445},
            {3.69400274,3.711611521,3.723587219,3.731832838,3.737434861,3.741235421,3.743848379,3.745610948,3.746818672,3.747644258,3.748204831,3.748586226,3.748846379,3.749023304,3.74914392,3.749226114,3.749282101,3.749320232,3.749346218,3.749363917,3.749375977,3.749384193,3.749389791,3.749393604,3.749396202},
            {2.725208706,2.743282444,2.755561245,2.7640086,2.769744205,2.773633716,2.776307022,2.77810992,2.7793451,2.780189371,2.780762591,2.781152573,2.781418574,2.781599473,2.781722796,2.781806835,2.781864077,2.781903063,2.781929632,2.781947728,2.781960058,2.781968458,2.781974181,2.78197808,2.781980736},
            {1.982689292,2.001125822,2.013639557,2.022242525,2.028080813,2.032038534,2.034758037,2.036591771,2.037847926,2.038706464,2.039289337,2.039685872,2.039956334,2.040140265,2.040265653,2.040351097,2.040409297,2.040448936,2.040475948,2.040494347,2.040506883,2.040515424,2.040521242,2.040525207,2.040527907},
            {1.4219689,1.440679405,1.453369217,1.462088157,1.468002658,1.472010856,1.474764475,1.476620948,1.477892556,1.478761596,1.479351573,1.479752927,1.480026671,1.48021283,1.480339736,1.480426215,1.480485119,1.480525237,1.480552576,1.480571197,1.480583885,1.480592529,1.480598418,1.48060243,1.480605163},
            {1.004653418,1.023564736,1.036382504,1.045185176,1.051154438,1.05519878,1.057976768,1.059849455,1.061132068,1.062008582,1.06260361,1.063008391,1.063284467,1.06347221,1.063600195,1.063687408,1.063746812,1.063787271,1.063814842,1.063833621,1.063846416,1.063855134,1.063861072,1.063865119,1.063867875},
            {0.697701097,0.716755365,0.729663312,0.738524541,0.744531876,0.748601242,0.75139605,0.753279904,0.754570085,0.755451733,0.756050229,0.75645736,0.756735037,0.756923866,0.75705259,0.757140307,0.757200054,0.757240746,0.757268476,0.757287363,0.757300233,0.757309,0.757314973,0.757319043,0.757321815},
            {0.474622119,0.493774915,0.50674428,0.515645015,0.52167785,0.525763885,0.528569855,0.530461099,0.531756279,0.532641313,0.533242095,0.533650774,0.533929504,0.534119047,0.534248258,0.534336306,0.534396279,0.534437124,0.534464959,0.534483918,0.534496836,0.534505636,0.534511632,0.534515717,0.534518499},
            {0.314545767,0.333764506,0.34677441,0.355700927,0.361750258,0.365847006,0.368660114,0.370556068,0.371854426,0.37274161,0.37334384,0.373753501,0.374032897,0.374222893,0.374352412,0.374440669,0.374500784,0.374541727,0.374569628,0.374588631,0.37460158,0.374610402,0.374616411,0.374620506,0.374623295},
            {0.201090074,0.220352094,0.233388209,0.242331187,0.248390945,0.252494412,0.255311972,0.257210851,0.258511177,0.25939969,0.260002814,0.260413079,0.260692886,0.26088316,0.261012869,0.261101255,0.261161458,0.26120246,0.261230402,0.261249433,0.261262401,0.261271235,0.261277254,0.261281354,0.261284148},
            {0.121475654,0.140765898,0.153818849,0.162772264,0.168838563,0.172946211,0.175766524,0.177667204,0.178968738,0.179858063,0.180461734,0.180872368,0.181152426,0.18134287,0.181472694,0.181561159,0.181621416,0.181662454,0.181690421,0.181709469,0.181722448,0.18173129,0.181737314,0.181741418,0.181744214},
            {0.066003991,0.085312717,0.098376541,0.107336616,0.113407046,0.117517313,0.12033934,0.122241136,0.123543416,0.124433242,0.125037249,0.12544811,0.125728322,0.12591887,0.126048765,0.126137279,0.126197568,0.126238629,0.12626661,0.126285669,0.126298655,0.126307502,0.126313529,0.126317635,0.126320433},
            {0.027526017,0.046846979,0.05991792,0.068882308,0.07495539,0.079067326,0.081890439,0.08379294,0.085095689,0.08598583,0.086590048,0.087001051,0.087281359,0.087471973,0.087601912,0.087690456,0.087750765,0.08779184,0.087819831,0.087838896,0.087851887,0.087860737,0.087866766,0.087870874,0.087873672},
            {0.000906841,0.020236017,0.033311694,0.042278929,0.048353749,0.052466774,0.055290592,0.057193548,0.0584966,0.059386944,0.059991298,0.060402392,0.060682762,0.060873418,0.061003385,0.061091948,0.061152271,0.061193355,0.061221352,0.061240421,0.061253414,0.061262266,0.061268297,0.061272405,0.061275205},
            {-0.017478138,0.001856626,0.014935506,0.023904656,0.02998064,0.03409439,0.036918677,0.038821935,0.040125188,0.041015667,0.04162011,0.042031264,0.042311675,0.042502358,0.042632344,0.04272092,0.042781252,0.042822341,0.042850343,0.042869414,0.04288241,0.042891263,0.042897294,0.042901404,0.042904203}
            };
        private static double[,] bc2TableL12A_epsilon = {
            {6.085226608,6.086397604,6.087256279,6.087874249,6.088305501,6.088602957,6.088809625,6.088949985,6.089046589,6.089112824,6.089157886,6.089188586,6.089209545,6.089223808,6.089233535,6.089240166,6.089244683,6.08924776,6.089249858,6.089251286,6.08925226,6.089252923,6.089253374,6.089253682,6.089253892},
            {4.794855411,4.795829663,4.796531594,4.797031629,4.797378383,4.797616594,4.797781661,4.79789357,4.797970503,4.798023207,4.798059045,4.798083452,4.79810011,4.798111445,4.798119174,4.798124442,4.798128031,4.798130476,4.798132142,4.798133277,4.79813405,4.798134577,4.798134936,4.79813518,4.798135347},
            {3.721317715,3.722149643,3.722735029,3.723146117,3.723428609,3.723621531,3.723754695,3.723844738,3.723906529,3.72394881,3.723977538,3.723997091,3.724010432,3.724019506,3.724025694,3.72402991,3.724032783,3.724034739,3.724036073,3.724036981,3.724037599,3.724038021,3.724038308,3.724038504,3.724038637},
            {2.858902562,2.859637043,2.860139733,2.860486595,2.860722225,2.860881926,2.860991597,2.8610655,2.861116098,2.861150665,2.861174125,2.861190082,2.861200964,2.861208363,2.861213407,2.861216844,2.861219185,2.861220779,2.861221866,2.861222606,2.86122311,2.861223453,2.861223687,2.861223847,2.861223955},
            {2.168952043,2.169620923,2.170065225,2.170365737,2.170567143,2.170702409,2.170794725,2.17085667,2.17089896,2.170927794,2.170947337,2.170960617,2.170969668,2.17097582,2.170980012,2.170982868,2.170984813,2.170986138,2.17098704,2.170987655,2.170988074,2.170988359,2.170988554,2.170988686,2.170988776},
            {1.621330232,1.621954434,1.62235667,1.622622978,1.622798806,1.622915676,1.622994867,1.623047742,1.623083718,1.623108189,1.623124749,1.62313599,1.623143645,1.623148846,1.623152389,1.623154802,1.623156445,1.623157564,1.623158326,1.623158845,1.623159199,1.62315944,1.623159604,1.623159716,1.623159792},
            {1.190902087,1.191493631,1.191863637,1.192103243,1.192258909,1.192361197,1.192429948,1.192475594,1.192506529,1.192527515,1.19254169,1.192551299,1.192557838,1.192562277,1.1925653,1.192567359,1.19256876,1.192569714,1.192570364,1.192570807,1.192571109,1.192571314,1.192571454,1.192571549,1.192571614},
            {0.858954408,0.859518583,0.859861377,0.860078365,0.860216924,0.860306825,0.860366701,0.860406198,0.860432845,0.860450866,0.860463011,0.860471232,0.86047682,0.860480612,0.860483192,0.860484949,0.860486144,0.860486958,0.860487513,0.86048789,0.860488147,0.860488323,0.860488442,0.860488523,0.860488579},
            {0.606339552,0.606876641,0.607193616,0.607389486,0.607512196,0.607590671,0.607642383,0.607676232,0.607698945,0.607714245,0.60772453,0.607731479,0.607736197,0.607739395,0.60774157,0.60774305,0.607744057,0.607744743,0.60774521,0.607745528,0.607745744,0.607745892,0.607745992,0.607746061,0.607746107},
            {0.418687531,0.419195126,0.419485765,0.419660669,0.419767861,0.419835238,0.419879057,0.419907464,0.419926392,0.41993908,0.41994758,0.419953309,0.419957192,0.419959821,0.419961608,0.419962823,0.419963649,0.419964212,0.419964595,0.419964856,0.419965033,0.419965154,0.419965237,0.419965293,0.419965331},
            {0.282455976,0.282930893,0.283194077,0.283347721,0.283439413,0.283495801,0.283531848,0.283554913,0.283570136,0.28358027,0.283587025,0.283591563,0.283594632,0.283596706,0.283598114,0.283599071,0.283599722,0.283600164,0.283600466,0.283600671,0.28360081,0.283600906,0.28360097,0.283601015,0.283601045},
            {0.185936002,0.186375847,0.186610926,0.18674331,0.186819703,0.18686533,0.186893804,0.186911681,0.186923313,0.186930975,0.186936044,0.186939431,0.186941713,0.186943252,0.186944294,0.186945002,0.186945483,0.186945809,0.186946032,0.186946183,0.186946286,0.186946356,0.186946404,0.186946437,0.186946459},
            {0.119280723,0.119684834,0.119892247,0.120004081,0.120065842,0.120101245,0.120122552,0.120135533,0.120143782,0.120149119,0.120152602,0.120154908,0.120156451,0.120157486,0.120158186,0.120158659,0.12015898,0.120159199,0.120159347,0.120159448,0.120159517,0.120159563,0.120159595,0.120159617,0.120159632},
            {0.074474272,0.074844027,0.075025498,0.075118326,0.075166667,0.07519274,0.07520753,0.075216068,0.075221251,0.075224482,0.075226532,0.07522786,0.075228734,0.075229315,0.075229704,0.075229966,0.075230143,0.075230263,0.075230345,0.0752304,0.075230438,0.075230463,0.075230481,0.075230493,0.075230501},
            {0.04505986,0.045398311,0.04555657,0.04563257,0.045669105,0.045687003,0.045696096,0.045700759,0.04570327,0.045704668,0.045705469,0.045705946,0.04570624,0.045706425,0.045706545,0.045706623,0.045706675,0.04570671,0.045706733,0.045706748,0.045706759,0.045706766,0.045706771,0.045706775,0.045706777},
            {0.02618851,0.026499718,0.026638055,0.026699727,0.02672626,0.026737255,0.026741549,0.02674295,0.026743216,0.026743073,0.026742826,0.026742589,0.026742395,0.026742249,0.026742142,0.026742066,0.026742012,0.026741975,0.02674195,0.026741932,0.02674192,0.026741912,0.026741906,0.026741903,0.0267419},
            {0.014387911,0.014676267,0.014798074,0.014847936,0.01486626,0.014871604,0.014871976,0.014870715,0.014869149,0.014867751,0.01486665,0.014865831,0.01486524,0.014864823,0.014864532,0.01486433,0.014864191,0.014864096,0.014864031,0.014863986,0.014863956,0.014863935,0.014863921,0.014863911,0.014863905},
            {0.007264923,0.007534777,0.007643319,0.007683757,0.007695552,0.007696412,0.007693677,0.007690309,0.007687295,0.007684904,0.007683129,0.00768185,0.007680945,0.007680315,0.007679878,0.007679577,0.00767937,0.007679229,0.007679132,0.007679066,0.007679021,0.00767899,0.007678969,0.007678955,0.007678945},
            {0.003139122,0.003394522,0.003492778,0.003525941,0.003532711,0.003530126,0.003525008,0.003520024,0.0035159,0.003512749,0.003510456,0.003508826,0.003507681,0.003506887,0.003506339,0.003505962,0.003505703,0.003505527,0.003505406,0.003505324,0.003505267,0.003505229,0.003505203,0.003505185,0.003505173},
            {0.000841732,0.001086211,0.001176738,0.001204454,0.00120747,0.001202316,0.001195421,0.001189235,0.001184285,0.001180569,0.001177892,0.001175999,0.001174676,0.00117376,0.001173129,0.001172696,0.001172399,0.001172196,0.001172057,0.001171963,0.001171898,0.001171855,0.001171825,0.001171804,0.00117179},
            {-0.000395933,-0.000159491,-7.46281E-05,-5.08936E-05,-5.06155E-05,-5.76414E-05,-6.58298E-05,-7.2891E-05,-7.84422E-05,-8.25699E-05,-8.55265E-05,-8.76091E-05,-8.90626E-05,-9.00664E-05,-9.07579E-05,-9.12323E-05,-9.15571E-05,-9.17789E-05,-9.19304E-05,-9.20338E-05,-9.21043E-05,-9.21524E-05,-9.21851E-05,-9.22074E-05,-9.22227E-05},
            {-0.001043473,-0.000812835,-0.00073205,-0.000711175,-0.000712862,-0.00072123,-0.000730345,-0.000738033,-0.000744015,-0.000748437,-0.000751594,-0.000753812,-0.000755359,-0.000756426,-0.000757161,-0.000757664,-0.000758009,-0.000758245,-0.000758405,-0.000758515,-0.00075859,-0.000758641,-0.000758676,-0.000758699,-0.000758715},
            {-0.001370857,-0.001144359,-0.001066476,-0.001047634,-0.001050716,-0.001060036,-0.001069808,-0.001077941,-0.001084227,-0.001088858,-0.001092157,-0.001094472,-0.001096084,-0.001097196,-0.001097961,-0.001098486,-0.001098845,-0.00109909,-0.001099258,-0.001099372,-0.00109945,-0.001099503,-0.001099539,-0.001099563,-0.00109958},
            {-0.001526894,-0.001303326,-0.001227492,-0.001210085,-0.001214151,-0.001224142,-0.001234378,-0.001242823,-0.001249325,-0.001254103,-0.001257501,-0.001259884,-0.001261543,-0.001262687,-0.001263473,-0.001264012,-0.001264381,-0.001264633,-0.001264805,-0.001264923,-0.001265003,-0.001265057,-0.001265094,-0.00126512,-0.001265137},
            {-0.001591525,-0.001370018,-0.001295625,-0.001279226,-0.001283983,-0.001294446,-0.001305007,-0.001313672,-0.001320324,-0.001325205,-0.001328674,-0.001331105,-0.001332796,-0.001333962,-0.001334763,-0.001335313,-0.001335689,-0.001335946,-0.001336121,-0.00133624,-0.001336322,-0.001336378,-0.001336415,-0.001336441,-0.001336459}
            };
        private static double[,] bc2TableL34P_epsilon = {
            {48.66022629,48.64444973,48.63463744,48.62845938,48.62457714,48.62210283,48.62048104,48.61942498,48.61871945,48.61824576,48.61792815,48.61771393,48.61756869,48.61747032,48.61740345,48.61735796,48.61732702,48.61730597,48.61729163,48.61728187,48.61727522,48.61727069,48.6172676,48.6172655,48.61726407},
            {39.50746897,39.49782797,39.49190275,39.48825105,39.48601066,39.48461447,39.48371669,39.48314095,39.48276074,39.48250765,39.482339,39.48222574,39.48214919,39.48209745,39.48206232,39.48203846,39.48202224,39.4820112,39.48200369,39.48199858,39.48199509,39.48199272,39.48199111,39.48199001,39.48198926},
            {31.73928639,31.73507843,31.732625,31.7312452,31.73048906,31.73007128,31.72983239,31.72969466,31.72961153,31.72956009,31.72952768,31.72950682,31.72949314,31.72948409,31.72947804,31.72947397,31.72947123,31.72946937,31.72946811,31.72946726,31.72946668,31.72946628,31.72946601,31.72946583,31.7294657},
            {25.34376876,25.34421559,25.34475408,25.34534135,25.34587498,25.34630967,25.346646,25.34689117,25.34706801,25.34719313,25.34728009,25.34734019,25.34738162,25.34741,25.34742944,25.34744274,25.34745181,25.347458,25.34746223,25.3474651,25.34746707,25.3474684,25.34746932,25.34746994,25.34747036},
            {20.07607168,20.08051077,20.08362512,20.08591127,20.08756158,20.08873574,20.08957169,20.09014977,20.09055277,20.09083159,20.09102248,20.09115309,20.09124253,20.09130351,20.09134517,20.09137358,20.09139296,20.09140616,20.09141516,20.09142129,20.09142547,20.09142832,20.09143026,20.09143158,20.09143248},
            {15.75094535,15.75880201,15.76412621,15.76787268,15.77048438,15.77229593,15.77356292,15.77442839,15.77502674,15.77543834,15.77571904,15.77591059,15.77604152,15.77613069,15.77619154,15.77623304,15.77626131,15.77628058,15.77629371,15.77630265,15.77630875,15.7763129,15.77631573,15.77631766,15.77631897},
            {12.21616973,12.22693631,12.23414332,12.23913499,12.24256707,12.24492283,12.24655804,12.24766909,12.2484344,12.24895951,12.249317,12.24956066,12.24972708,12.24984035,12.24991761,12.24997029,12.25000618,12.25003062,12.25004729,12.25005864,12.25006637,12.25007164,12.25007523,12.25007768,12.25007934},
            {9.365977637,9.379178195,9.387958798,9.39399083,9.398108265,9.400918689,9.402861515,9.404177745,9.405082546,9.405702502,9.406124146,9.406411349,9.406607407,9.406740817,9.4068318,9.406893817,9.406936068,9.406964847,9.406984461,9.406997821,9.407006925,9.407013127,9.407017353,9.407020232,9.407022193},
            {7.084171741,7.099377506,7.109451603,7.116337602,7.121017085,7.124200137,7.126394981,7.12787926,7.128898291,7.129595903,7.130070074,7.130392921,7.130613249,7.130763144,7.130865356,7.130935021,7.130982479,7.131014804,7.131036834,7.13105184,7.131062064,7.13106903,7.131073776,7.131077009,7.131079212},
            {5.288280992,5.305092965,5.316199456,5.323765344,5.328891525,5.332370374,5.334765106,5.336382595,5.337492141,5.338251268,5.338767042,5.339118116,5.339357663,5.33952061,5.339631714,5.339707434,5.339759015,5.339794147,5.33981809,5.339834398,5.33984551,5.339853081,5.339858238,5.339861752,5.339864146},
            {3.895616053,3.913679394,3.925586281,3.933677411,3.939147803,3.942854174,3.945402462,3.947122195,3.948301171,3.949107465,3.949655128,3.950027835,3.950282108,3.950455057,3.950572973,3.950653332,3.950708071,3.950745354,3.950770762,3.950788068,3.95079986,3.950807893,3.950813367,3.950817095,3.950819636},
            {2.831762737,2.850773524,2.863282712,2.871767284,2.877494651,2.881370472,2.884032928,2.885828588,2.887059082,2.887900353,2.888471655,2.888860393,2.889125577,2.889305935,2.889428897,2.889512693,2.889569771,2.889608647,2.889635141,2.889653185,2.889665481,2.889673858,2.889679565,2.889683453,2.889686102},
            {2.031210992,2.050919196,2.063868499,2.072638963,2.078552279,2.082550344,2.085294985,2.087145218,2.088412701,2.089279067,2.08986732,2.09026755,2.090540554,2.090726222,2.090852799,2.090939056,2.090997811,2.091037828,2.091065099,2.091083673,2.091096329,2.091104952,2.091110826,2.091114828,2.091117555},
            {1.437964529,1.458172287,1.471434169,1.480406336,1.486450182,1.490533743,1.49333571,1.495223937,1.496517139,1.497400937,1.498000958,1.498409163,1.498687591,1.498876942,1.499006026,1.499093991,1.499153907,1.499194715,1.499222525,1.499241466,1.499254373,1.499263166,1.499269156,1.499273237,1.499276017},
            {1.003746253,1.024304103,1.037782954,1.04689406,1.053027293,1.057169147,1.060010075,1.061924067,1.063234681,1.064130269,1.064738242,1.065151833,1.065433924,1.06562576,1.065756537,1.065845653,1.065906354,1.065947696,1.065975869,1.065995058,1.066008133,1.066017041,1.06602311,1.066027244,1.066030061},
            {0.689646819,0.71044545,0.724071951,0.733276795,0.739469926,0.743650643,0.746517451,0.748448511,0.749770638,0.750674011,0.75128723,0.751704373,0.751988878,0.752182351,0.752314242,0.752404117,0.752465335,0.752507028,0.752535441,0.752554793,0.752567979,0.752576963,0.752583083,0.752587252,0.752590093},
            {0.464458915,0.485420413,0.499145595,0.508412464,0.514644915,0.518850989,0.521734607,0.523676717,0.525006281,0.525914675,0.526531274,0.526950702,0.52723676,0.527431286,0.527563894,0.527654257,0.527715806,0.527757725,0.527786292,0.527805749,0.527819007,0.527828039,0.527834192,0.527838384,0.52784124},
            {0.304393334,0.32546295,0.339252732,0.348559722,0.354817359,0.359039554,0.361933799,0.363882865,0.365217098,0.366128636,0.366747349,0.367168206,0.367455233,0.367650417,0.367783472,0.367874139,0.367935896,0.367977956,0.368006618,0.368026141,0.368039443,0.368048505,0.368054679,0.368058885,0.368061751},
            {0.191584228,0.212724373,0.226555618,0.235887996,0.242161382,0.246393563,0.249294343,0.251247666,0.252584743,0.253498193,0.254118189,0.254539911,0.254827525,0.255023107,0.255156432,0.255247283,0.255309164,0.25535131,0.25538003,0.255399592,0.255412921,0.255422002,0.255428188,0.255432403,0.255435274},
            {0.112728472,0.1339141,0.147771614,0.157119816,0.163402883,0.167641134,0.170545852,0.172501722,0.173840495,0.17475508,0.175375835,0.175798069,0.17608603,0.176281847,0.176415332,0.176506291,0.176568246,0.176610442,0.176639196,0.176658781,0.176672126,0.176681218,0.176687412,0.176691631,0.176694506},
            {0.057967098,0.079181965,0.09305606,0.10241408,0.108703061,0.112944973,0.115852043,0.117809423,0.119149194,0.120064446,0.120685645,0.121108178,0.121396342,0.121592295,0.121725872,0.121816895,0.121878893,0.121921118,0.121949892,0.121969491,0.121982845,0.121991943,0.121998141,0.122002363,0.12200524},
            {0.020116085,0.041349815,0.055234416,0.06459855,0.070891156,0.075135281,0.078043757,0.080002033,0.081342393,0.082258035,0.082879494,0.083302201,0.083590482,0.083786515,0.083920146,0.084011206,0.084073228,0.08411547,0.084144256,0.084163863,0.084177222,0.084186324,0.084192524,0.084196748,0.084199626},
            {-0.005970069,0.015275913,0.029167227,0.038535201,0.044830048,0.049075523,0.051984846,0.053943656,0.055284365,0.056200237,0.056821849,0.057244658,0.057533008,0.057729087,0.05786275,0.057953831,0.058015868,0.05805812,0.058086913,0.058106524,0.058119887,0.05812899,0.058135192,0.058139417,0.058142296},
            {-0.023916848,-0.002662849,0.01123279,0.020603199,0.026899446,0.031145751,0.03405559,0.036014721,0.037355638,0.038271648,0.03889335,0.03931622,0.03960461,0.039800716,0.039934398,0.040025491,0.040087537,0.040129795,0.040158591,0.040178205,0.040191569,0.040200674,0.040206877,0.040211103,0.040213982},
            {-0.036250776,-0.014991504,-0.001093062,0.008278902,0.014576027,0.018822847,0.021733,0.023692326,0.025033369,0.02594946,0.026571216,0.026994121,0.027282535,0.027478658,0.02761235,0.027703451,0.027765502,0.027807762,0.027836562,0.027856177,0.027869542,0.027878648,0.027884851,0.027889077,0.027891957}
            };
        private static double[,] bc2TableL34A_epsilon = {
            {5.34099964,	5.34386408,	5.34620195,	5.34799065,	5.34928706,	5.35020316,	5.35084984,	5.35129372,	5.35160140,	5.35181337,	5.35195805,	5.35205683,	5.35212437,	5.35217038,	5.35220178,	5.35222320,	5.35223779,	5.35224773,	5.35225451,	5.35225913,	5.35226228,	5.35226442,	5.35226588,	5.35226687,	5.35226755},
            {4.10855374,	4.11083585,	4.11271915,	4.11416918,	4.11522418,	4.11597150,	4.11649988,	4.11686294,	4.11711477,	4.11728835,	4.11740686,	4.11748779,	4.11754314,	4.11758084,	4.11760658,	4.11762413,	4.11763609,	4.11764424,	4.11764979,	4.11765358,	4.11765616,	4.11765792,	4.11765911,	4.11765993,	4.11766048},
            {3.09941173,	3.10124705,	3.10277556,	3.10395879,	3.10482257,	3.10543576,	3.10586991,	3.10616850,	3.10637574,	3.10651864,	3.10661624,	3.10668290,	3.10672849,	3.10675956,	3.10678076,	3.10679522,	3.10680508,	3.10681179,	3.10681637,	3.10681949,	3.10682161,	3.10682306,	3.10682405,	3.10682472,	3.10682518},
            {2.30531670,	2.30680843,	2.30806070,	2.30903484,	2.30974821,	2.31025563,	2.31061537,	2.31086300,	2.31103498,	2.31115360,	2.31123464,	2.31129001,	2.31132788,	2.31135368,	2.31137130,	2.31138331,	2.31139150,	2.31139708,	2.31140088,	2.31140347,	2.31140524,	2.31140644,	2.31140726,	2.31140782,	2.31140820},
            {1.68644016,	1.68765637,	1.68868586,	1.68949090,	1.69008240,	1.69050405,	1.69080340,	1.69100965,	1.69115298,	1.69125189,	1.69131948,	1.69136567,	1.69139726,	1.69141879,	1.69143349,	1.69144351,	1.69145035,	1.69145500,	1.69145818,	1.69146034,	1.69146181,	1.69146281,	1.69146350,	1.69146396,	1.69146428},
            {1.21088809,	1.21187329,	1.21271645,	1.21338020,	1.21386994,	1.21421999,	1.21446894,	1.21464067,	1.21476010,	1.21484256,	1.21489893,	1.21493745,	1.21496381,	1.21498178,	1.21499404,	1.21500241,	1.21500811,	1.21501200,	1.21501464,	1.21501645,	1.21501768,	1.21501852,	1.21501909,	1.21501948,	1.21501974},
            {0.85134486,	0.85212764,	0.85280917,	0.85335100,	0.85375318,	0.85404173,	0.85424744,	0.85438957,	0.85448852,	0.85455688,	0.85460364,	0.85463561,	0.85465749,	0.85467240,	0.85468258,	0.85468952,	0.85469426,	0.85469748,	0.85469968,	0.85470118,	0.85470220,	0.85470290,	0.85470337,	0.85470370,	0.85470392},
            {0.58625032,	0.58685088,	0.58738918,	0.58782383,	0.58814941,	0.58838430,	0.58855235,	0.58866873,	0.58874987,	0.58880599,	0.58884440,	0.58887067,	0.58888866,	0.58890092,	0.58890929,	0.58891501,	0.58891890,	0.58892155,	0.58892336,	0.58892459,	0.58892543,	0.58892601,	0.58892640,	0.58892666,	0.58892684},
            {0.39438775,	0.39482122,	0.39523050,	0.39556953,	0.39582714,	0.39601458,	0.39614941,	0.39624310,	0.39630857,	0.39635392,	0.39638499,	0.39640626,	0.39642082,	0.39643076,	0.39643754,	0.39644217,	0.39644532,	0.39644747,	0.39644894,	0.39644994,	0.39645062,	0.39645108,	0.39645140,	0.39645162,	0.39645176},
            {0.25937950,	0.25966077,	0.25995459,	0.26020887,	0.26040658,	0.26055236,	0.26065808,	0.26073192,	0.26078370,	0.26081965,	0.26084431,	0.26086120,	0.26087278,	0.26088069,	0.26088608,	0.26088977,	0.26089228,	0.26089399,	0.26089516,	0.26089595,	0.26089650,	0.26089687,	0.26089712,	0.26089729,	0.26089741},
            {0.16674136,	0.16688638,	0.16707847,	0.16725874,	0.16740442,	0.16751413,	0.16759470,	0.16765142,	0.16769139,	0.16771923,	0.16773838,	0.16775152,	0.16776053,	0.16776668,	0.16777089,	0.16777376,	0.16777572,	0.16777705,	0.16777796,	0.16777858,	0.16777900,	0.16777929,	0.16777949,	0.16777962,	0.16777971},
            {0.10473869,	0.10476482,	0.10486934,	0.10498637,	0.10508781,	0.10516694,	0.10522624,	0.10526849,	0.10529850,	0.10531951,	0.10533400,	0.10534397,	0.10535081,	0.10535549,	0.10535869,	0.10536088,	0.10536237,	0.10536339,	0.10536408,	0.10536455,	0.10536487,	0.10536509,	0.10536524,	0.10536534,	0.10536541},
            {0.06424713,	0.06417253,	0.06420367,	0.06426807,	0.06433284,	0.06438670,	0.06442843,	0.06445876,	0.06448055,	0.06449593,	0.06450659,	0.06451395,	0.06451902,	0.06452248,	0.06452486,	0.06452648,	0.06452759,	0.06452834,	0.06452886,	0.06452921,	0.06452945,	0.06452961,	0.06452972,	0.06452980,	0.06452985},
            {0.03844977,	0.03829246,	0.03826389,	0.03828571,	0.03832090,	0.03835441,	0.03838204,	0.03840279,	0.03841800,	0.03842887,	0.03843646,	0.03844172,	0.03844536,	0.03844786,	0.03844957,	0.03845074,	0.03845154,	0.03845208,	0.03845246,	0.03845271,	0.03845288,	0.03845300,	0.03845308,	0.03845314,	0.03845317},
            {0.02235795,	0.02213459,	0.02205871,	0.02204692,	0.02205885,	0.02207639,	0.02209294,	0.02210619,	0.02211625,	0.02212358,	0.02212877,	0.02213239,	0.02213491,	0.02213665,	0.02213784,	0.02213866,	0.02213922,	0.02213960,	0.02213986,	0.02214004,	0.02214016,	0.02214024,	0.02214030,	0.02214034,	0.02214036},
            {0.01252496,	0.01225018,	0.01213767,	0.01209998,	0.01209402,	0.01209929,	0.01210736,	0.01211486,	0.01212096,	0.01212559,	0.01212893,	0.01213131,	0.01213297,	0.01213413,	0.01213492,	0.01213547,	0.01213585,	0.01213610,	0.01213628,	0.01213640,	0.01213648,	0.01213653,	0.01213657,	0.01213660,	0.01213661},
            {0.00665539,	0.00634136,	0.00620105,	0.00614376,	0.00612428,	0.00612030,	0.00612197,	0.00612514,	0.00612827,	0.00613086,	0.00613282,	0.00613425,	0.00613527,	0.00613599,	0.00613649,	0.00613683,	0.00613707,	0.00613723,	0.00613734,	0.00613741,	0.00613747,	0.00613750,	0.00613753,	0.00613754,	0.00613755},
            {0.00327118,	0.00292775,	0.00276670,	0.00269482,	0.00266531,	0.00265448,	0.00265141,	0.00265137,	0.00265229,	0.00265337,	0.00265431,	0.00265505,	0.00265559,	0.00265599,	0.00265626,	0.00265646,	0.00265659,	0.00265668,	0.00265674,	0.00265679,	0.00265682,	0.00265684,	0.00265685,	0.00265686,	0.00265687},
            {0.00140759,	0.00104253,	0.00086628,	0.00078375,	0.00074692,	0.00073108,	0.00072456,	0.00072218,	0.00072151,	0.00072149,	0.00072168,	0.00072191,	0.00072211,	0.00072227,	0.00072238,	0.00072247,	0.00072252,	0.00072257,	0.00072259,	0.00072261,	0.00072263,	0.00072264,	0.00072264,	0.00072265,	0.00072265},
            {0.00043600,	0.00005530,	-0.00013189,	-0.00022209,	-0.00026418,	-0.00028360,	-0.00029260,	-0.00029664,	-0.00029847,	-0.00029927,	-0.00029961,	-0.00029975,	-0.00029980,	-0.00029981,	-0.00029981,	-0.00029980,	-0.00029980,	-0.00029979,	-0.00029979,	-0.00029979,	-0.00029979,	-0.00029978,	-0.00029978,	-0.00029978,	-0.00029978},
            {-0.00003714,	-0.00042897,	-0.00062394,	-0.00071957,	-0.00076538,	-0.00078735,	-0.00079810,	-0.00080332,	-0.00080596,	-0.00080732,	-0.00080804,	-0.00080843,	-0.00080866,	-0.00080879,	-0.00080887,	-0.00080892,	-0.00080895,	-0.00080897,	-0.00080898,	-0.00080899,	-0.00080900,	-0.00080900,	-0.00080901,	-0.00080901,	-0.00080901},
            {-0.00024363,	-0.00064332,	-0.00084376,	-0.00094321,	-0.00099164,	-0.00101538,	-0.00102736,	-0.00103342,	-0.00103663,	-0.00103837,	-0.00103936,	-0.00103993,	-0.00104027,	-0.00104049,	-0.00104063,	-0.00104072,	-0.00104077,	-0.00104081,	-0.00104084,	-0.00104086,	-0.00104087,	-0.00104088,	-0.00104088,	-0.00104089,	-0.00104089},
            {-0.00031284,	-0.00071803,	-0.00092229,	-0.00102441,	-0.00107466,	-0.00109964,	-0.00111247,	-0.00111911,	-0.00112272,	-0.00112474,	-0.00112590,	-0.00112660,	-0.00112703,	-0.00112731,	-0.00112748,	-0.00112760,	-0.00112767,	-0.00112773,	-0.00112776,	-0.00112778,	-0.00112780,	-0.00112781,	-0.00112782,	-0.00112782,	-0.00112783},
            {-0.00031400,	-0.00072302,	-0.00092994,	-0.00103391,	-0.00108543,	-0.00111128,	-0.00112470,	-0.00113174,	-0.00113562,	-0.00113783,	-0.00113913,	-0.00113991,	-0.00114040,	-0.00114072,	-0.00114092,	-0.00114105,	-0.00114114,	-0.00114120,	-0.00114125,	-0.00114127,	-0.00114129,	-0.00114130,	-0.00114131,	-0.00114132,	-0.00114132},
            {-0.00028307,	-0.00069476,	-0.00090353,	-0.00100879,	-0.00106118,	-0.00108763,	-0.00110147,	-0.00110879,	-0.00111286,	-0.00111520,	-0.00111658,	-0.00111743,	-0.00111796,	-0.00111830,	-0.00111852,	-0.00111867,	-0.00111877,	-0.00111884,	-0.00111888,	-0.00111891,	-0.00111893,	-0.00111894,	-0.00111895,	-0.00111896,	-0.00111896}
            };

        # endregion

        // numOfHolesizes x numOfResCurves x numOfCols
        private List<BWBoreholeCorrectionSpline> bcSplines;

        // input
        private double rmSurface;             // surface mud resistivity, ohmm
        private double surfaceTemperature;           // surface temperature, ℃
        private double boreholeTemperature;           // borehole temperature, ℃
        private double rmBorehole;             // borehole mud resistivity, ohmm
        private bool enableDielectricConstantCorrection;

        public double RmSurface
        {
            get { return rmSurface; }
            set { rmSurface = value; calculateBoreholeMudResistivity(); }
        }
        public double SurfaceTemperature
        {
            get { return surfaceTemperature; }
            set { surfaceTemperature = value; calculateBoreholeMudResistivity(); }
        }
        public double BoreholeTemperature
        {
            get { return boreholeTemperature; }
            set { boreholeTemperature = value; calculateBoreholeMudResistivity(); }
        }
        public double Holesize
        {
            get { return holesize; }
            set { holesize = value; calculateBoreholeMudResistivity(); }
        }
        public bool EnableDielectricConstantCorrection
        {
            get { return enableDielectricConstantCorrection; }
            set { enableDielectricConstantCorrection = value; }
        }

        // holesize
        private double holesize;        // in
        private static int numOfHolesizes = 3;
        private static double[] fixedHolesizes = new double[] { 8.5, 9.5, 9.875 };
        private int holesizeIndex1;     // if holesize < fixedHolesizes[0], holesizeIndex1 = 0, holesizeIndex2 = 1, use extrapolation
        private int holesizeIndex2;     // if holesize > fixedHolesizes[numOfHolesizes-1], holesizeIndex1 = numOfHolesizes-2, holesizeIndex2 = numOfHolesizes-1, use extrapolation

        // mud resistivity
        //private double rm;        // ohmm
        private static int numOfRms = numOfCols;
        private static double[] fixedRms = new double[] { 0.02,	0.02936,	0.043,	0.0632,	0.0928,	0.136,	0.2,	0.293,	0.43,	0.632,
            0.928,	1.362,	2,	2.935,	4.308,	6.324,	9.283,	13.625,	20,	29.355,	43.088,	63.245,	92.831,	136.258,	200 };
        private int rmIndex1;     // if rm < fixedRms[0], rmIndex1 = 0, rmIndex2 = 1, use extrapolation
        private int rmIndex2;     // if rm > fixedRms[numOfrms-1], rmIndex1 = numOfRms-2, rmIndex2 = numOfRms-1, use extrapolation

        // Rcor
        private static int numOfRcors = numOfRows;
        private static double[] fixedRcors = new double[] { 0.1, 0.146, 0.215, 0.316, 0.464, 0.681, 1, 1.467, 2.154, 3.162, 
            4.641, 6.812, 10, 14.677, 21.544, 31.622, 46.4158, 68.129, 100, 146.779, 215.443, 316.227, 464.158, 681.292, 1000 };

        public BWBoreholeCorrection(double holesizeIn, double surfaceMudResIn, double surfaceTempIn, bool enableDCCIn)
        {
            holesize = holesizeIn;
            rmSurface = surfaceMudResIn;
            surfaceTemperature = surfaceTempIn;
            boreholeTemperature = BWDataset.NO_READING;
            enableDielectricConstantCorrection = enableDCCIn;

            locateHolesizeIndices();
            bcSplines = new List<BWBoreholeCorrectionSpline>();

            calculateBoreholeMudResistivity();
        }
 
        //public BWBoreholeCorrection(double holesizeIn, double surfaceMudResIn, double surfaceTempIn, double boreholeTempIn)
        //{
        //    holesize = holesizeIn;
        //    rmSurface = surfaceMudResIn;
        //    surfaceTemperature = surfaceTempIn;
        //    boreholeTemperature = boreholeTempIn;

        //    locateHolesizeIndices();
        //    splines = new BWCubicSpline[numOfHolesizes, 8, numOfCols];
        //    initial();
        //}

        private void setBoreholeTemperature(double bhTemp)
        {
            if (Math.Abs(boreholeTemperature - bhTemp) < 1.0e-6) return;

            boreholeTemperature = bhTemp;
            calculateBoreholeMudResistivity();
        }

        private void calculateBoreholeMudResistivity()
        {
            rmBorehole = mudResistivityByTemp(rmSurface, surfaceTemperature, boreholeTemperature);
            locateRmIndices();
            
            String msg = String.Format("initial() {0} {1}, {2}", rmBorehole, rmIndex1, rmIndex2);
            //System.Diagnostics.Debug.WriteLine(msg);
        }

        // Rm(t) = Rm0 / (1 + 0.023 * (t-18)), t: ℃, Rm: ohmm
        // Rm(t2) = Rm(t1) * (1 + 0.023 * (t1-18)) / (1 + 0.023 * (t2-18))
        private static double mudResistivityByTemp(double Rm1, double t1, double t2)
        {
            if (BWDataset.IsNoReading(t1) == true || BWDataset.IsNoReading(t2) == true) return Rm1;

            return Rm1 * (1 + 0.023 * (t1 - 18)) / (1 + 0.023 * (t2 - 18));
        }
        private void locateHolesizeIndices()
        {
            if (holesize < fixedHolesizes[0])
            {
                holesizeIndex1 = 0;
                holesizeIndex2 = 1;
                return;
            }
            else if (holesize >= fixedHolesizes[numOfHolesizes-1])
            {
                holesizeIndex1 = numOfHolesizes-2;
                holesizeIndex2 = numOfHolesizes-1;
                return;
            }

            // fixedHolesizes[0] <= holesize < fixedHolesizes[numOfHolesizes-1]
            for (int i = 0; i < numOfHolesizes; i++)
            {
                if (holesize >= fixedHolesizes[i] && holesize < fixedHolesizes[i+1])
                {
                    holesizeIndex1 = i;
                    holesizeIndex2 = i + 1;
                    return;
                }
            }

            return;
        }
        private void locateRmIndices()
        {
            double rm = rmBorehole;
            if (rm < fixedRms[0])
            {
                rmIndex1 = 0;
                rmIndex2 = 1;
                return;
            }
            else if (rm >= fixedRms[numOfRms - 1])
            {
                rmIndex1 = numOfRms - 2;
                rmIndex2 = numOfRms - 1;
                return;
            }

            // fixedRms[0] <= rm < fixedRms[numOfRms-1]
            for (int i = 0; i < numOfRms; i++)
            {
                if (rm >= fixedRms[i] && rm < fixedRms[i + 1])
                {
                    rmIndex1 = i;
                    rmIndex2 = i + 1;
                    return;
                }
            }

            return;
        }

        private double[,] getTable(int holesizeIndex, BWEnumResCurves curve, bool enableDCC)
        {
            if (holesizeIndex == 0)
            {
                switch (curve)
                {
                    case BWEnumResCurves.H12P: return enableDCC ? bc0TableH12P_epsilon : bc0TableH12P;
                    case BWEnumResCurves.H12A: return enableDCC ? bc0TableH12A_epsilon : bc0TableH12A;
                    case BWEnumResCurves.H34P: return enableDCC ? bc0TableH34P_epsilon : bc0TableH34P;
                    case BWEnumResCurves.H34A: return enableDCC ? bc0TableH34A_epsilon : bc0TableH34A;
                    case BWEnumResCurves.L12P: return enableDCC ? bc0TableL12P_epsilon : bc0TableL12P;
                    case BWEnumResCurves.L12A: return enableDCC ? bc0TableL12A_epsilon : bc0TableL12A;
                    case BWEnumResCurves.L34P: return enableDCC ? bc0TableL34P_epsilon : bc0TableL34P;
                    case BWEnumResCurves.L34A: return enableDCC ? bc0TableL34A_epsilon : bc0TableL34A;
                }
            }
            else if (holesizeIndex == 1)
            {
                switch (curve)
                {
                    case BWEnumResCurves.H12P: return enableDCC ? bc1TableH12P_epsilon : bc1TableH12P;
                    case BWEnumResCurves.H12A: return enableDCC ? bc1TableH12A_epsilon : bc1TableH12A;
                    case BWEnumResCurves.H34P: return enableDCC ? bc1TableH34P_epsilon : bc1TableH34P;
                    case BWEnumResCurves.H34A: return enableDCC ? bc1TableH34A_epsilon : bc1TableH34A;
                    case BWEnumResCurves.L12P: return enableDCC ? bc1TableL12P_epsilon : bc1TableL12P;
                    case BWEnumResCurves.L12A: return enableDCC ? bc1TableL12A_epsilon : bc1TableL12A;
                    case BWEnumResCurves.L34P: return enableDCC ? bc1TableL34P_epsilon : bc1TableL34P;
                    case BWEnumResCurves.L34A: return enableDCC ? bc1TableL34A_epsilon : bc1TableL34A;
                }
            }
            else if (holesizeIndex == 2)
            {
                switch (curve)
                {
                    case BWEnumResCurves.H12P: return enableDCC ? bc2TableH12P_epsilon : bc2TableH12P;
                    case BWEnumResCurves.H12A: return enableDCC ? bc2TableH12A_epsilon : bc2TableH12A;
                    case BWEnumResCurves.H34P: return enableDCC ? bc2TableH34P_epsilon : bc2TableH34P;
                    case BWEnumResCurves.H34A: return enableDCC ? bc2TableH34A_epsilon : bc2TableH34A;
                    case BWEnumResCurves.L12P: return enableDCC ? bc2TableL12P_epsilon : bc2TableL12P;
                    case BWEnumResCurves.L12A: return enableDCC ? bc2TableL12A_epsilon : bc2TableL12A;
                    case BWEnumResCurves.L34P: return enableDCC ? bc2TableL34P_epsilon : bc2TableL34P;
                    case BWEnumResCurves.L34A: return enableDCC ? bc2TableL34A_epsilon : bc2TableL34A;
                }
            }

            return null;                
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bhTemp"></param>
        /// <param name="Ra">It actually is pa - airHang</param>
        /// <param name="curve"></param>
        /// <returns></returns>
        public double BoreholeCorrection(double bhTemp, double Ra, BWEnumResCurves curve)
        {
            setBoreholeTemperature(bhTemp);

            // holesizeIndex1
            double Rcor11 = boreholeCorrection(holesizeIndex1, rmIndex1, Ra, curve);
            double Rcor12 = boreholeCorrection(holesizeIndex1, rmIndex2, Ra, curve);

            double Rcor1 = 0;
            if (Math.Abs(fixedRms[rmIndex2] - fixedRms[rmIndex1]) < 1.0e-6) Rcor1 = Rcor11;
            else Rcor1 = Rcor11 + (Rcor12 - Rcor11) * (rmBorehole - fixedRms[rmIndex1]) / (fixedRms[rmIndex2] - fixedRms[rmIndex1]);

            // holesizeIndex2
            double Rcor21 = boreholeCorrection(holesizeIndex2, rmIndex1, Ra, curve);
            double Rcor22 = boreholeCorrection(holesizeIndex2, rmIndex2, Ra, curve);

            double Rcor2 = 0;
            if (Math.Abs(fixedRms[rmIndex2] - fixedRms[rmIndex1]) < 1.0e-6) Rcor2 = Rcor21;
            else Rcor2 = Rcor21 + (Rcor22 - Rcor21) * (rmBorehole - fixedRms[rmIndex1]) / (fixedRms[rmIndex2] - fixedRms[rmIndex1]);

            double Rcor = Ra;
            if (Math.Abs(fixedHolesizes[holesizeIndex2] - fixedHolesizes[holesizeIndex1]) < 1.0e-6) Rcor = Rcor1;
            else Rcor = Rcor1 + (Rcor2 - Rcor1) * (holesize - fixedHolesizes[holesizeIndex1]) / (fixedHolesizes[holesizeIndex2] - fixedHolesizes[holesizeIndex1]);

            return Rcor;
        }

        private double boreholeCorrection(int holesizeIndex, int rmIndex, double Ra, BWEnumResCurves curve)
        {
            BWCubicSpline spline = getSpline(holesizeIndex, curve, rmIndex, enableDielectricConstantCorrection);
            if (spline == null)
            {
                double[,] table = getTable(holesizeIndex, curve, enableDielectricConstantCorrection);
                if (table == null || table.GetLength(0) != numOfRows || table.GetLength(1) != numOfCols) return Ra;

                double[] x = new double[numOfRows];
                double[] y = new double[numOfRows];
                for (int i = 0; i < numOfRows; i++)
                {
                    x[i] = table[i, rmIndex];
                    y[i] = fixedRcors[i];
                    //y[i] = table[i, rmIndex];
                    //x[i] = fixedRcors[i];
                }

                BWBoreholeCorrectionSpline bcSpline = new BWBoreholeCorrectionSpline();
                bcSpline.BoreholeSizeIndex = holesizeIndex;
                bcSpline.BoreholeMudResIndex = rmIndex;
                bcSpline.Curve = curve;
                spline = new BWCubicSpline();
                spline.SetData(numOfRows, x, y);
                bcSpline.Spline = spline;
            }

            double Rcor = spline.GetValue(Ra);
            //double Rcor = BWRtTables.Newton(spline, Ra, 0.1);

            // limit Rcor in [0.01, 2000]
            if (Rcor < 0.01) Rcor = 0.01;
            else if (Rcor > 2000) Rcor = 2000;

            return Rcor;
        }
        private BWCubicSpline getSpline(int hsIndex, BWEnumResCurves curve, int rmIndex, bool enableDCC)
        {
            if (bcSplines == null) return null;

            foreach (BWBoreholeCorrectionSpline bcSpline in bcSplines)
            {
                if (bcSpline.BoreholeSizeIndex == hsIndex &&
                    bcSpline.Curve == curve &&
                    bcSpline.BoreholeMudResIndex == rmIndex &&
                    bcSpline.EnableDielectricConstantCorrection == enableDCC) return bcSpline.Spline;
            }

            return null;
        }

        public static void Test()
        {
            double holesize = 8.5;
            double mudResistivity = 0.01;
            double surfaceTemperature = 30;
            BWBoreholeCorrection bhco = new BWBoreholeCorrection(holesize, mudResistivity, surfaceTemperature, false);
            BWBoreholeCorrection bhco_eps = new BWBoreholeCorrection(holesize, mudResistivity, surfaceTemperature, true);
            double bhTemp = 100;

            int m = 0;

            int k = 50;
            double min = 0;
            double max = (m % 2 == 0) ? 100 : 15;
            double step = (max - min) / k;
            for (int i = 0; i < k; i++)
            {
                double pa = min + (max - min) * i / k;
                double rt = BWNSRtTables.BWRtTables.GetRtValue(pa, (BWEnumResCurves)(m));
                double bc = bhco.BoreholeCorrection(bhTemp, pa, (BWEnumResCurves)(m));
                double bc_eps = bhco_eps.BoreholeCorrection(bhTemp, pa, (BWEnumResCurves)(m));
                System.Diagnostics.Debug.WriteLine(String.Format("{0} {1} {2} {3}", pa, rt, bc, bc_eps));
            }
            String msg = String.Format("Borehole Res: {0} {1}, {2}", bhco_eps.rmBorehole, bhco_eps.rmIndex1, bhco_eps.rmIndex2);
            System.Diagnostics.Debug.WriteLine(msg);
        }
    }    
}
