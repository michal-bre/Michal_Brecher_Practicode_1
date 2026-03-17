# File Bundler CLI (filestofile)

תיאור
-----
`filestofile` הוא כלי שורת פקודה קטן ב-.NET שמאגד קבצים מתוך התיקייה הנוכחית לקובץ פלט יחיד.

מה הכלי עושה
----------------
- סורק את כל הקבצים בתיקיית העבודה (כולל תת-תיקיות), מדלג על `bin`, `obj` ותיקיות דיבאג.
- ניתן לסנן לפי שפות/סיומות באמצעות `--language` (`-l`) — לדוגמה `cs`, `js`, `txt` או `all`.
- ניתן למיין לפי שם או סוג (סיומת) דרך `--sort` (`-s`) — ברירת מחדל: `name`.
- אפשר להוסיף הערות מקור לפני כל קובץ עם `--note` (`-n`) (יכתוב את הנתיב היחסי כמקור).
- אפשר להסיר שורות ריקות עם `--remove-empty-lines` (`-rel`).
- אפשר להוסיף כותרת מחבר בעזרת `--author` (`-a`).
- יש פקודה עזר `create-rsp` שיוצרת קובץ תגובת ריצה (`bundle-response.rsp`) עם פרמטרים שנבחרו.

קבצים מרכזיים
----------------
- `Program.cs` — מימוש הלוגיקה של ה-CLI והפקודות.
- `filestofile.csproj` — הגדרת הפרויקט ותלות ב-`System.CommandLine`.

בניית והרצה
--------------
1. לבנות:

```
dotnet build
```

2. להריץ ישירות עם פרמטרים:

```
dotnet run --project filestofile -- bundle --language cs --output bundle.txt --note --sort type --remove-empty-lines --author "My Name"
```

3. להריץ באמצעות קובץ תגובה שנוצר:

```
dotnet @bundle-response.rsp
```

דוגמאות שימוש
---------------
- לאגד את כל קבצי C# לספרייה אחת, לשמור ל-`bundle.txt` ולהוסיף הערות מקור:

```
dotnet run --project filestofile -- bundle -l cs -o bundle.txt -n
```

- לאגד את כל הקבצים מכל השפות (all) ולמיין לפי סיומת:

```
dotnet run --project filestofile -- bundle -l all -o all-bundle.txt -s type
```

הערות נוספות
---------------
- קובץ ה-`bundle-response.rsp` נוצר בתיקיית העבודה כאשר מריצים `create-rsp`; הפקודה כותבת לתוכו את הפרמטרים ואז ניתן להריץ בעזרת `dotnet @bundle-response.rsp`.
- הקוד משתמש ב-`System.CommandLine` לטיפול בפרמטרים ופקודות.

