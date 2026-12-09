//                            File Type Classifier

// Today's focus is **enums, string handling, file extensions, switch expressions, and unit testing**.

//                                 Scenario

// You are developing a document management application. 

// The application needs to identify a file's category
// based on its extension so that it can organize uploaded files.

// Implement a method that receives a filename and returns its category.


//                       Requirements

// 1. Image extensions: `.jpg`, `.jpeg`, `.png`, `.gif`.
// 2. Document extensions: `.pdf`, `.docx`, `.txt`.
// 3. Audio extensions: `.mp3`, `.wav`.
// 4. Extension matching must be case-insensitive. For example,
//  `PHOTO.PNG` must be recognized as an image.
// 5. Return `Other` for unsupported extensions or filenames without
//  an extension. Throw `ArgumentException` for null, empty, or whitespace-only filenames.