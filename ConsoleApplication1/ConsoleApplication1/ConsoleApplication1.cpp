#include <iostream>
#include <locale.h>

using namespace std;

void runTask2() {
    setlocale(LC_ALL, "rus");
    int n;
    cout << "Введите размер массива n:" << endl;
    cin >> n;

    int* a = new int[n];
    cout << "Введите" << n << "целых чисел:" << endl;
    for (int i = 0; i < n; ++i)
        cin >> a[i];

    int k;
    cout << "Введите k (сдвиг вправо, k>0): " << endl;
    cin >> k;

    if (n > 0) {
        k %= n;
        for (int step = 0; step < k; ++step) {
            int last = a[n - 1];
            for (int i = n - 1; i > 0; --i) {
                a[i] = a[i - 1];
                a[0] = last;
            }
        }
    }

    cout << "Результат после циклического сдвига вправо на" << k << " элементов:" << endl;
    for ( int i = 0; i < n; ++i) {
        cout << a[i] << " ";
    }
    cout << endl;

    delete[] a;
}