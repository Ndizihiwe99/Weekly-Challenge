// ### **Acceptance checks**

//Unit tests using **xUnit** to verify:

// | Input                  | Expected result            |
// | ---                    | ---                        |
// | `holiday.jpg`          | `Image`                    |
// | `report.pdf`           | `Document`                 |
// | `recording.wav`        | `Audio`                    |
// | `PHOTO.PNG`            | `Image`                    |
// | `archive.zip`          | `Other`                    |
// | `README`               | `Other`                    |
// | `null` or empty string | Throws `ArgumentException` |

using Xunit;

class FileTypeClassifiersTests
{
    public void FileType_Extension_test()
    {
        
    }
}