import subprocess

def run_test():
    # Format: Choice -> [Inputs] -> Enter to continue
    inputs = [
        "1", "Alice", "90", "", # Add Alice
        "1", "Bob", "80", "",   # Add Bob
        "2", "",                # Display
        "3", "Alice", "",       # Search Alice
        "3", "Charlie", "",     # Search Charlie
        "4", "",                # Average
        "5", "",                # Max/Min
        "6"                     # Exit
    ]
    input_str = "\n".join(inputs) + "\n"
    
    process = subprocess.Popen(
        ['dotnet', 'run', '--project', 'StudentGradeSystem.Console/StudentGradeSystem.Console.csproj'],
        stdin=subprocess.PIPE,
        stdout=subprocess.PIPE,
        stderr=subprocess.PIPE,
        text=True,
        cwd='/home/ubuntu/StudentGradeSystem'
    )
    
    stdout, stderr = process.communicate(input=input_str)
    print(stdout)
    if stderr:
        print("ERRORS:")
        print(stderr)

if __name__ == "__main__":
    run_test()
